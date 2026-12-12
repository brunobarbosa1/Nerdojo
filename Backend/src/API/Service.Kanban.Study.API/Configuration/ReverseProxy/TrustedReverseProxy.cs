using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace Service.Kanban.Study.API.Configuration.ReverseProxy;

internal static class TrustedReverseProxy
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
}
