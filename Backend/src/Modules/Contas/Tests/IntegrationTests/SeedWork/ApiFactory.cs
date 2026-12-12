using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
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
    int? leiturasAoMesmoTempo = null,
    IReadOnlyDictionary<string, string>? configuracao = null) : WebApplicationFactory<Program>
{
    public const string IpDoProxy = "192.0.2.10";

    public const string UrlPublica = "https://nerdojo.exemplo";

    public const string CabecalhoDeIpDoCliente = "X-Ip-Do-Cliente-Em-Teste";

    public static readonly string ChaveDeAssinatura = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

    public static readonly string CertificadoDasChavesEmBase64 = NovoCertificadoDasChaves(tamanho: 2048);

    public static string NovoCertificadoDasChaves(int tamanho)
    {
        using var rsa = RSA.Create(tamanho);
        var pedido = new CertificateRequest("CN=chaves-de-teste", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificado = pedido.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));

        return Convert.ToBase64String(Encoding.ASCII.GetBytes($"{certificado.ExportCertificatePem()}\n{rsa.ExportPkcs8PrivateKeyPem()}"));
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(ambiente);
        builder.UseSetting("ConnectionStrings:Database", connectionString);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Authentication:Jwt:SigningKey", chaveDeAssinatura);
        builder.UseSetting("ReverseProxy:TrustedAddresses:0", IpDoProxy);
        builder.UseSetting("App:UrlPublica", UrlPublica);
        builder.UseSetting("App:CertificadoDasChaves", CertificadoDasChavesEmBase64);
        builder.UseSetting("Email:Servidor", ContasApi.CaixaDeEntrada.Servidor);
        builder.UseSetting("Email:Porta", $"{ContasApi.CaixaDeEntrada.Porta}");
        builder.UseSetting("Email:Seguranca", "Nenhuma");
        builder.UseSetting("Email:Remetente", "Nerdojo <nao-responda@nerdojo.exemplo>");
        builder.UseSetting("Email:MaximoPorHora", "100000");
        foreach (var (nome, valor) in configuracao ?? new Dictionary<string, string>())
        {
            builder.UseSetting(nome, valor);
        }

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
