using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Service.Kanban.Study.API.Configuration.RateLimiting;

internal static class TooManyRequestsResponse
{
    private static readonly TimeSpan WaitWhenTheLimiterDoesNotKnow = TimeSpan.FromSeconds(1);

    public static ValueTask WriteAsync(OnRejectedContext context, CancellationToken cancellationToken) =>
        WriteAsync(context.HttpContext, context.Lease);

    public static async ValueTask WriteAsync(HttpContext httpContext, RateLimitLease lease)
    {
        var wait = lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter) ? retryAfter : WaitWhenTheLimiterDoesNotKnow;
        var seconds = Math.Max(1, (int)Math.Ceiling(wait.TotalSeconds));

        httpContext.Response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);

        await httpContext.RequestServices.GetRequiredService<IProblemDetailsService>().TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status429TooManyRequests,
                Title = "Muitas requisições",
                Detail = "Espere o tempo indicado em Retry-After, em segundos, e tente de novo.",
            },
        });
    }
}
