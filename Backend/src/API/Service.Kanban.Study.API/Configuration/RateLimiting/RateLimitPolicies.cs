using System.Net;
using System.Net.Sockets;
using System.Threading.RateLimiting;
using Service.Kanban.Study.API.Configuration.Tenancy;
using Microsoft.AspNetCore.RateLimiting;

namespace Service.Kanban.Study.API.Configuration.RateLimiting;

public static class RateLimitPolicies
{
    public const string Login = "login";

    public const string Cadastro = "cadastro";

    public const string PedidoDeLink = "pedido-de-link";

    public const string UsoDeLink = "uso-de-link";

    public const string TrocaDeSenha = "troca-de-senha";

    public const int ChangesWaitingPerAccount = 20;

    public const int ReadsAtATimePerAccount = 4;

    public const int ReadsWaitingPerAccount = 20;

    public const string ReadsAtATimeSetting = "RateLimiting:ReadsAtATime";

    private const int BytesOfAnIpv6Network = 8;

    private const string UnknownClient = "desconhecido";

    private const string NotLimited = "sem-limite";

    private const string AllReads = "todas-as-leituras";

    public static IServiceCollection AddRateLimitPolicies(this IServiceCollection services)
    {
        services.AddSingleton<HourlyRequestLimiter>();
        services.AddRateLimiter(_ => { });
        services.AddOptions<RateLimiterOptions>().Configure<IConfiguration>((options, configuration) =>
        {
            var readsAtATime = configuration.GetValue<int>(ReadsAtATimeSetting);

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = TooManyRequestsResponse.WriteAsync;
            options.GlobalLimiter = PartitionedRateLimiter.CreateChained(
                PartitionedRateLimiter.Create<HttpContext, string>(ConcurrencyPerAccount),
                PartitionedRateLimiter.Create<HttpContext, string>(context => ReadsOfAllAccounts(context, readsAtATime)));
            options.AddPolicy(Login, context => PerClientIp(context, permitLimit: 10, window: TimeSpan.FromMinutes(1)));
            options.AddPolicy(Cadastro, context => PerClientIp(context, permitLimit: 5, window: TimeSpan.FromHours(1)));
            options.AddPolicy(PedidoDeLink, context => PerClientIp(context, permitLimit: 10, window: TimeSpan.FromHours(1)));
            options.AddPolicy(UsoDeLink, context => PerClientIp(context, permitLimit: 10, window: TimeSpan.FromMinutes(1)));
            options.AddPolicy(TrocaDeSenha, context => PerAccount(context, permitLimit: 10, window: TimeSpan.FromHours(1)));
        });

        return services;
    }

    private static RateLimitPartition<string> ConcurrencyPerAccount(HttpContext context)
    {
        if (!TryGetAccount(context, out var account))
        {
            return RateLimitPartition.GetNoLimiter(NotLimited);
        }

        return OnlyReads(context.Request.Method)
            ? AtATime($"leitura:{account}", ReadsAtATimePerAccount, ReadsWaitingPerAccount)
            : AtATime($"alteracao:{account}", permitLimit: 1, ChangesWaitingPerAccount);
    }

    private static RateLimitPartition<string> ReadsOfAllAccounts(HttpContext context, int readsAtATime) =>
        OnlyReads(context.Request.Method) && TryGetAccount(context, out _)
            ? AtATime(AllReads, readsAtATime, queueLimit: 0)
            : RateLimitPartition.GetNoLimiter(NotLimited);

    private static bool TryGetAccount(HttpContext context, out Guid account) =>
        Guid.TryParse(context.User.FindFirst(TenantResolutionMiddleware.ClaimType)?.Value, out account);

    private static RateLimitPartition<string> AtATime(string key, int permitLimit, int queueLimit) =>
        RateLimitPartition.GetConcurrencyLimiter(
            key,
            _ => new ConcurrencyLimiterOptions
            {
                PermitLimit = permitLimit,
                QueueLimit = queueLimit,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            });

    private static bool OnlyReads(string method) =>
        HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);

    private static RateLimitPartition<string> PerClientIp(HttpContext context, int permitLimit, TimeSpan window) =>
        InWindow(ClientNetwork(context.Connection.RemoteIpAddress), permitLimit, window);

    private static RateLimitPartition<string> PerAccount(HttpContext context, int permitLimit, TimeSpan window) =>
        TryGetAccount(context, out var account)
            ? InWindow(account.ToString(), permitLimit, window)
            : RateLimitPartition.GetNoLimiter(NotLimited);

    private static RateLimitPartition<string> InWindow(string key, int permitLimit, TimeSpan window) =>
        RateLimitPartition.GetFixedWindowLimiter(
            key,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0,
            });

    private static string ClientNetwork(IPAddress? address) =>
        address switch
        {
            null => UnknownClient,
            { IsIPv4MappedToIPv6: true } => address.MapToIPv4().ToString(),
            { AddressFamily: AddressFamily.InterNetworkV6 } => Convert.ToHexString(address.GetAddressBytes(), 0, BytesOfAnIpv6Network),
            _ => address.ToString(),
        };
}
