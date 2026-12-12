using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Service.Kanban.Study.API.Configuration.Errors;

internal sealed partial class ApplicationExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ApplicationExceptionHandler> logger) : IExceptionHandler
{
    private const string SecondsToRetryWhenBusy = "5";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            InvalidCommandException invalidCommand => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Dados inválidos",
                Extensions = { ["errors"] = invalidCommand.Errors },
            },
            TenantNotResolvedException => new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Acesso negado",
            },
            NotFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Não encontrado",
                Detail = "O registro não existe ou não está disponível para esta conta.",
            },
            BusinessRuleValidationException brokenRule => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Regra de negócio violada",
                Detail = brokenRule.Details,
            },
            UniqueConstraintViolationException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Regra de negócio violada",
                Detail = "Já existe um registro com esses dados.",
            },
            ConcurrentChangeException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Alteração simultânea",
                Detail = "Estes dados foram alterados ao mesmo tempo. Confira e tente de novo.",
            },
            BadHttpRequestException badRequest => new ProblemDetails
            {
                Status = badRequest.StatusCode,
                Title = "Requisição recusada",
            },
            _ when DatabaseAvailability.IsUnavailable(exception) => new ProblemDetails
            {
                Status = StatusCodes.Status503ServiceUnavailable,
                Title = "Serviço ocupado",
                Detail = "Espere o tempo indicado em Retry-After, em segundos, e tente de novo.",
            },
            _ => null,
        };

        if (problemDetails is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;
        if (problemDetails.Status == StatusCodes.Status503ServiceUnavailable)
        {
            httpContext.Response.Headers.RetryAfter = SecondsToRetryWhenBusy;
            LogDatabaseUnavailable(logger, exception);
        }

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception,
        });
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Database unavailable: request answered with 503.")]
    private static partial void LogDatabaseUnavailable(ILogger logger, Exception exception);
}
