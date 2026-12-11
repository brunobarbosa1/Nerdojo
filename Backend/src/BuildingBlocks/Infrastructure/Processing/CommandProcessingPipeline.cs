using Service.Kanban.Study.BuildingBlocks.Application;
using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

/// The explicit replacement for the original logging → validation → unit-of-work decorators (ADR 0019).
/// Every command, public or internal, goes through exactly these steps, in this order:
/// 1. logging scope (module, command id, correlation id)
/// 2. FluentValidation validators of the command
/// 3. the command handler
/// 4. mark internal command as processed (same transaction)
/// 5. unit of work commit: domain events → handlers + outbox, then SaveChanges.
internal sealed class CommandProcessingPipeline(
    IServiceProvider serviceProvider,
    IUnitOfWork unitOfWork,
    IExecutionContextAccessor executionContextAccessor,
    ModuleDescriptor module,
    ILogger<CommandProcessingPipeline> logger)
{
    public async Task ExecuteAsync(ICommand command, CancellationToken cancellationToken)
    {
        var handlerInterface = typeof(ICommandHandler<>).MakeGenericType(command.GetType());

        await ExecuteCoreAsync<object?>(
            command,
            command.Id,
            async () =>
            {
                var handler = serviceProvider.GetRequiredService(handlerInterface);
                await HandlerInvoker.InvokeAsync(handlerInterface, handler, command, cancellationToken);
                return null;
            },
            cancellationToken);
    }

    public Task<TResult> ExecuteAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken)
    {
        var handlerInterface = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResult));

        return ExecuteCoreAsync(
            command,
            command.Id,
            () =>
            {
                var handler = serviceProvider.GetRequiredService(handlerInterface);
                return HandlerInvoker.InvokeAsync<TResult>(handlerInterface, handler, command, cancellationToken);
            },
            cancellationToken);
    }

    private async Task<TResult> ExecuteCoreAsync<TResult>(
        object command,
        Guid commandId,
        Func<Task<TResult>> handle,
        CancellationToken cancellationToken)
    {
        var commandName = command.GetType().Name;
        var scopeState = new Dictionary<string, object?>
        {
            ["Module"] = module.Name,
            ["CommandId"] = commandId,
            ["CorrelationId"] = executionContextAccessor.IsAvailable ? executionContextAccessor.CorrelationId : null,
        };

        using (logger.BeginScope(scopeState))
        {
            try
            {
                logger.LogInformation("Executing command {Command}", commandName);

                await ValidateAsync(command, cancellationToken);

                var result = await handle();

                if (command is InternalCommandBase internalCommand)
                {
                    await unitOfWork.MarkInternalCommandAsProcessedAsync(internalCommand.Id, cancellationToken);
                }

                await unitOfWork.CommitAsync(cancellationToken);

                logger.LogInformation("Command {Command} processed successfully", commandName);

                return result;
            }
            catch (Exception exception) when (exception is BusinessRuleValidationException or InvalidCommandException)
            {
                logger.LogWarning("Command {Command} rejected: {Reason}", commandName, exception.Message);
                throw;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Command {Command} processing failed", commandName);
                throw;
            }
        }
    }

    private async Task ValidateAsync(object command, CancellationToken cancellationToken)
    {
        var validatorInterface = typeof(IValidator<>).MakeGenericType(command.GetType());
        var validators = serviceProvider.GetServices(validatorInterface).OfType<IValidator>();

        var errors = new List<string>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(new ValidationContext<object>(command), cancellationToken);
            errors.AddRange(result.Errors.Select(error => error.ErrorMessage));
        }

        if (errors.Count > 0)
        {
            throw new InvalidCommandException(errors);
        }
    }
}
