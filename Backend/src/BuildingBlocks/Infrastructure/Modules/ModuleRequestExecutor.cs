using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

public static class ModuleRequestExecutor
{
    public static async Task ExecuteCommandAsync(
        IServiceProvider moduleServiceProvider,
        ICommand command,
        CancellationToken cancellationToken)
    {
        await using var scope = moduleServiceProvider.CreateAsyncScope();
        EnsureTenantWhenRequired(scope.ServiceProvider);
        var pipeline = scope.ServiceProvider.GetRequiredService<CommandProcessingPipeline>();
        await pipeline.ExecuteAsync(command, cancellationToken);
    }

    public static async Task<TResult> ExecuteCommandAsync<TResult>(
        IServiceProvider moduleServiceProvider,
        ICommand<TResult> command,
        CancellationToken cancellationToken)
    {
        await using var scope = moduleServiceProvider.CreateAsyncScope();
        EnsureTenantWhenRequired(scope.ServiceProvider);
        var pipeline = scope.ServiceProvider.GetRequiredService<CommandProcessingPipeline>();
        return await pipeline.ExecuteAsync(command, cancellationToken);
    }

    public static async Task<TResult> ExecuteQueryAsync<TResult>(
        IServiceProvider moduleServiceProvider,
        IQuery<TResult> query,
        CancellationToken cancellationToken)
    {
        await using var scope = moduleServiceProvider.CreateAsyncScope();
        EnsureTenantWhenRequired(scope.ServiceProvider);
        var handlerInterface = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResult));
        var handler = scope.ServiceProvider.GetRequiredService(handlerInterface);
        return await HandlerInvoker.InvokeAsync<TResult>(handlerInterface, handler, query, cancellationToken);
    }

    private static void EnsureTenantWhenRequired(IServiceProvider scopedProvider)
    {
        var module = scopedProvider.GetRequiredService<ModuleDescriptor>();
        if (module.IsTenantScoped && TenantScope.Current is null)
        {
            throw new TenantNotResolvedException(module.Name);
        }
    }
}
