using System.Net;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;

namespace Service.Kanban.Study.API.Configuration.ReverseProxy;

internal static partial class TrustedReverseProxy
{
    public const string AddressesSection = "ReverseProxy:TrustedAddresses";

    public static IServiceCollection AddTrustedReverseProxy(this IServiceCollection services)
    {
        services.AddOptions<ForwardedHeadersOptions>().Configure<IConfiguration>((options, configuration) =>
        {
            var addresses = configuration.GetSection(AddressesSection).Get<string[]>() ?? [];

            options.ForwardedHeaders = addresses.Length == 0
                ? ForwardedHeaders.None
                : ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.ForwardLimit = 1;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
            foreach (var address in addresses)
            {
                options.KnownProxies.Add(IPAddress.Parse(address));
            }
        });

        return services;
    }

    public static void WarnWhenNoReverseProxyIsTrusted(this WebApplication app)
    {
        var trustsSomeProxy = app.Services.GetRequiredService<IOptions<ForwardedHeadersOptions>>().Value.KnownProxies.Count > 0;
        if (!trustsSomeProxy && !app.Environment.IsDevelopment())
        {
            LogNoTrustedProxy(app.Logger, AddressesSection);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Setting} is empty: behind a reverse proxy, every visitor shares the same per-IP limits.")]
    private static partial void LogNoTrustedProxy(ILogger logger, string setting);
}
