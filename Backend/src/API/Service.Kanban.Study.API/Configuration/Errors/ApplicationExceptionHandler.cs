using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Service.Kanban.Study.API.Configuration.Errors;

/// Maps expected exceptions to RFC 9457 problem details:
/// InvalidCommandException → 400, TenantNotResolvedException → 403, NotFoundException → 404,
/// BusinessRuleValidationException → 409.
internal sealed class ApplicationExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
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
                Title = "Tenant required",
                Detail = "This resource belongs to a customer account. Sign in with a user that has a tenant_id claim.",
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
                Extensions = { ["rule"] = brokenRule.BrokenRule.GetType().Name },
            },
            _ => null,
        };

        if (problemDetails is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception,
        });
    }
}
