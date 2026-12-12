using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public sealed class ApiFactory(
    string connectionString,
    string chaveDeAssinatura,
    string ambiente = "Testing",
    bool iniciaOsModulos = true,
    int? leiturasAoMesmoTempo = null) : WebApplicationFactory<Program>
{
    public const string IpDoProxy = "192.0.2.10";

    public const string CabecalhoDeIpDoCliente = "X-Ip-Do-Cliente-Em-Teste";

    public static readonly string ChaveDeAssinatura = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(ambiente);
        builder.UseSetting("ConnectionStrings:Database", connectionString);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Authentication:Jwt:SigningKey", chaveDeAssinatura);
        builder.UseSetting("ReverseProxy:TrustedAddresses:0", IpDoProxy);
        if (leiturasAoMesmoTempo is not null)
        {
            builder.UseSetting("RateLimiting:ReadsAtATime", $"{leiturasAoMesmoTempo}");
        }

        builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, IpDoClienteStartupFilter>());
        if (!iniciaOsModulos)
        {
            builder.ConfigureTestServices(services =>
            {
                var hostedServiceDosModulos = services.Single(descriptor =>
                    descriptor.ServiceType == typeof(IHostedService)
                    && descriptor.ImplementationType?.Name == "ModulesHostedService");
                services.Remove(hostedServiceDosModulos);
            });
        }
    }

    private sealed class IpDoClienteStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) =>
            app =>
            {
                app.Use(async (context, proximo) =>
                {
                    if (IPAddress.TryParse(context.Request.Headers[CabecalhoDeIpDoCliente], out var ip))
                    {
                        context.Connection.RemoteIpAddress = ip;
                    }

                    await proximo(context);
                });
                next(app);
            };
    }
}
