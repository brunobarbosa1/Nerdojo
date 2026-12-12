using System.Threading.RateLimiting;
using Service.Kanban.Study.API.Configuration.Tenancy;

namespace Service.Kanban.Study.API.Configuration.RateLimiting;

public static class RateLimitPolicies
{
    public const string Login = "login";

    public const string Cadastro = "cadastro";

    public const int ChangesWaitingPerAccount = 20;

    private const string UnknownClient = "desconhecido";

    private const string NotLimited = "sem-limite";

    public static IServiceCollection AddRateLimitPolicies(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = TooManyRequestsResponse.WriteAsync;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(OneChangeAtATimePerAccount);
            options.AddPolicy(Login, context => PerClientIp(context, permitLimit: 10, window: TimeSpan.FromMinutes(1)));
            options.AddPolicy(Cadastro, context => PerClientIp(context, permitLimit: 5, window: TimeSpan.FromHours(1)));
        });

    private static RateLimitPartition<string> OneChangeAtATimePerAccount(HttpContext context)
    {
        var tenantClaim = context.User.FindFirst(TenantResolutionMiddleware.ClaimType)?.Value;
        if (!Guid.TryParse(tenantClaim, out var account) || OnlyReads(context.Request.Method))
        {
            return RateLimitPartition.GetNoLimiter(NotLimited);
        }

        return RateLimitPartition.GetConcurrencyLimiter(
            account.ToString(),
            _ => new ConcurrencyLimiterOptions
            {
                PermitLimit = 1,
                QueueLimit = ChangesWaitingPerAccount,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            });
    }

    private static bool OnlyReads(string method) =>
        HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);

    private static RateLimitPartition<string> PerClientIp(HttpContext context, int permitLimit, TimeSpan window) =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? UnknownClient,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0,
            });
}
