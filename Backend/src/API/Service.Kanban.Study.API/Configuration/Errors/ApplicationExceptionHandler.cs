using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Service.Kanban.Study.API.Configuration.Errors;

internal sealed class ApplicationExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    private const string SecondsToRetryWhenBusy = "5";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            InvalidCommandException invalidCommand => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Command validation error",
                Extensions = { ["errors"] = invalidCommand.Errors },
            },
            TenantNotResolvedException => new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Acesso negado",
            },
            NotFoundException notFound => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Resource not found",
                Detail = notFound.Message,
            },
            BusinessRuleValidationException brokenRule => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Business rule broken",
                Detail = brokenRule.Details,
            },
            UniqueConstraintViolationException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Business rule broken",
                Detail = "Já existe um registro com esses dados.",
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
        }

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception,
        });
    }
}
