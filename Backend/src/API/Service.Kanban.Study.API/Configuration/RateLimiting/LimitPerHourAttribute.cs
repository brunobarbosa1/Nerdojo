using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Service.Kanban.Study.API.Configuration.RateLimiting;

[AttributeUsage(AttributeTargets.Method)]
public sealed class LimitPerHourAttribute(int permitLimit) : Attribute, IAsyncActionFilter
{
    public int PermitLimit { get; } = permitLimit;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var key = context.ActionArguments.Values.OfType<IRateLimitedRequest>().FirstOrDefault()?.RateLimitKey;
        if (key is null)
        {
            await next();
            return;
        }

        var limiter = context.HttpContext.RequestServices.GetRequiredService<HourlyRequestLimiter>();
        using var lease = limiter.Acquire($"{context.ActionDescriptor.Id}:{key}", PermitLimit);
        if (lease.IsAcquired)
        {
            await next();
            return;
        }

        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await TooManyRequestsResponse.WriteAsync(context.HttpContext, lease);
        context.Result = new EmptyResult();
    }
}
