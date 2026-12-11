using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public sealed class ApiFactory(string connectionString, string chaveDeAssinatura) : WebApplicationFactory<Program>
{
    public const string CabecalhoDeIpDoCliente = "X-Ip-Do-Cliente-Em-Teste";

    public static readonly string ChaveDeAssinatura = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Database", connectionString);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Authentication:Jwt:SigningKey", chaveDeAssinatura);
        builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, IpDoClienteStartupFilter>());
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
