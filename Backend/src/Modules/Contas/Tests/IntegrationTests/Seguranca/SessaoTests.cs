using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed partial class SessaoTests : TestBase
{
    [Test]
    public async Task RotasProtegidas_SemCookie_Retornam401()
    {
        var rotas = RotasProtegidas();
        using var cliente = NovoCliente(guardarCookies: false);

        var rotasSem401 = new List<string>();
        foreach (var (metodo, caminho) in rotas)
        {
            var resposta = await cliente.SendAsync(new HttpRequestMessage(new HttpMethod(metodo), caminho));
            if (resposta.StatusCode != HttpStatusCode.Unauthorized)
            {
                rotasSem401.Add($"{metodo} {caminho} -> {(int)resposta.StatusCode}");
            }
        }

        Assert.That(rotas, Is.Not.Empty);
        Assert.That(rotasSem401, Is.Empty);
    }

    [Test]
    public async Task ObterContaAtual_ComCookieValido_Retorna200()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await ObterContaAtualComTokenAsync(cliente, token);

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task ObterContaAtual_ComTokenAdulterado_Retorna401()
    {
        var token = await CadastrarERetornarTokenAsync();
        var tokenAdulterado = TrocarContaNoPayload(token, Guid.NewGuid());
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await ObterContaAtualComTokenAsync(cliente, tokenAdulterado);

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task ObterContaAtual_ComTokenExpirado_Retorna401()
    {
        var contaId = new JsonWebToken(await CadastrarERetornarTokenAsync()).Subject;
        var agora = DateTime.UtcNow;
        var tokenExpirado = CriarToken(contaId, ApiFactory.ChaveDeAssinatura, emitidoEm: agora.AddHours(-13), expiraEm: agora.AddHours(-1));
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await ObterContaAtualComTokenAsync(cliente, tokenExpirado);

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task ObterContaAtual_ComTokenAssinadoPorOutraChave_Retorna401()
    {
        var contaId = new JsonWebToken(await CadastrarERetornarTokenAsync()).Subject;
        var agora = DateTime.UtcNow;
        var outraChave = Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var tokenDeOutraChave = CriarToken(contaId, outraChave, emitidoEm: agora, expiraEm: agora.AddHours(1));
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await ObterContaAtualComTokenAsync(cliente, tokenDeOutraChave);

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    private static List<(string Metodo, string Caminho)> RotasProtegidas()
    {
        var endpoints = ContasApi.Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints;

        return endpoints
            .OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is null)
            .SelectMany(endpoint => (endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? ["GET"])
                .Select(metodo => (metodo, "/" + ParametroDeRota().Replace(endpoint.RoutePattern.RawText!.TrimStart('/'), Guid.NewGuid().ToString()))))
            .ToList();
    }

    private static string TrocarContaNoPayload(string token, Guid outraContaId)
    {
        var partes = token.Split('.');
        var payload = JsonNode.Parse(Base64UrlEncoder.Decode(partes[1]))!;
        payload[JwtRegisteredClaimNames.Sub] = outraContaId.ToString();
        payload["tenant_id"] = outraContaId.ToString();
        partes[1] = Base64UrlEncoder.Encode(payload.ToJsonString());
        return string.Join('.', partes);
    }

    private static string CriarToken(string contaId, string chave, DateTime emitidoEm, DateTime expiraEm)
    {
        var configuracao = ContasApi.Factory.Services.GetRequiredService<IConfiguration>();

        return new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false }.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = configuracao["Authentication:Jwt:Issuer"],
            Audience = configuracao["Authentication:Jwt:Audience"],
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, contaId),
                new Claim("tenant_id", contaId),
                new Claim("permission", "Quadro.Gerenciar"),
            ]),
            IssuedAt = emitidoEm,
            NotBefore = emitidoEm,
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave)),
                SecurityAlgorithms.HmacSha256),
        });
    }

    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex ParametroDeRota();
}
