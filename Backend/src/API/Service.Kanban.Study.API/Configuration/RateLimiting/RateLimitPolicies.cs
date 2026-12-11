using System.Threading.RateLimiting;

namespace Service.Kanban.Study.API.Configuration.RateLimiting;

public static class RateLimitPolicies
{
    public const string Login = "login";

    public const string Cadastro = "cadastro";

    private const string UnknownClient = "desconhecido";

    public static IServiceCollection AddRateLimitPolicies(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(Login, context => PerClientIp(context, permitLimit: 10, window: TimeSpan.FromMinutes(1)));
            options.AddPolicy(Cadastro, context => PerClientIp(context, permitLimit: 5, window: TimeSpan.FromHours(1)));
        });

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
