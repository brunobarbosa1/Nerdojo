using System.Net;
using System.Security.Claims;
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

    [TestCase(TokenInvalido.ExpiradoHaCincoSegundos)]
    [TestCase(TokenInvalido.AssinadoPorOutraChave)]
    [TestCase(TokenInvalido.SemAssinatura)]
    [TestCase(TokenInvalido.DeOutroEmissor)]
    [TestCase(TokenInvalido.ParaOutraAudiencia)]
    [TestCase(TokenInvalido.SemExpiracao)]
    public async Task ObterContaAtual_ComTokenInvalido_Retorna401SemDetalharOMotivo(TokenInvalido tipo)
    {
        var tokenDaSessao = new JsonWebToken(await CadastrarERetornarTokenAsync());
        var tokenInvalido = CriarTokenInvalido(tipo, tokenDaSessao);
        using var cliente = NovoCliente(guardarCookies: false);

        var respostaAoTokenValido = await ObterContaAtualComTokenAsync(cliente, CriarTokenValido(tokenDaSessao));
        var resposta = await ObterContaAtualComTokenAsync(cliente, tokenInvalido);

        Assert.Multiple(() =>
        {
            Assert.That(respostaAoTokenValido.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(resposta.Headers.WwwAuthenticate.ToString(), Is.EqualTo("Bearer"));
        });
    }

    [Test]
    public async Task ObterContaAtual_ComVersaoDaSessaoAusenteOuDeOutraConta_Retorna401()
    {
        var sessao = new JsonWebToken(await CadastrarERetornarTokenAsync());
        var sessaoDeOutraConta = new JsonWebToken(await CadastrarERetornarTokenAsync());
        using var cliente = NovoCliente(guardarCookies: false);

        var semVersao = await ObterContaAtualComTokenAsync(cliente, CriarTokenValido(sessao, versao: null));
        var comVersaoDeOutraConta = await ObterContaAtualComTokenAsync(cliente, CriarTokenValido(sessao, sessaoDeOutraConta.GetClaim("sessao")));

        Assert.Multiple(() =>
        {
            Assert.That(semVersao.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(comVersaoDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    [Test]
    public async Task ObterContaAtual_ComTokenValidoSoNoHeaderAuthorization_Retorna401()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var requisicao = new HttpRequestMessage(HttpMethod.Get, "/api/v1/contas/atual");
        requisicao.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var resposta = await cliente.SendAsync(requisicao);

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

    public enum TokenInvalido
    {
        ExpiradoHaCincoSegundos,
        AssinadoPorOutraChave,
        SemAssinatura,
        DeOutroEmissor,
        ParaOutraAudiencia,
        SemExpiracao,
    }

    private static string CriarTokenInvalido(TokenInvalido tipo, JsonWebToken sessao)
    {
        var configuracao = ContasApi.Factory.Services.GetRequiredService<IConfiguration>();
        var emissor = configuracao["Authentication:Jwt:Issuer"]!;
        var audiencia = configuracao["Authentication:Jwt:Audience"]!;
        var chave = Convert.FromBase64String(ApiFactory.ChaveDeAssinatura);
        var agora = DateTime.UtcNow;

        return tipo switch
        {
            TokenInvalido.ExpiradoHaCincoSegundos => CriarToken(sessao.Subject, sessao.GetClaim("sessao"), chave, emissor, audiencia, agora.AddHours(-1), agora.AddSeconds(-5)),
            TokenInvalido.AssinadoPorOutraChave => CriarToken(sessao.Subject, sessao.GetClaim("sessao"), System.Security.Cryptography.RandomNumberGenerator.GetBytes(48), emissor, audiencia, agora, agora.AddHours(1)),
            TokenInvalido.SemAssinatura => SemAssinatura(CriarToken(sessao.Subject, sessao.GetClaim("sessao"), chave, emissor, audiencia, agora, agora.AddHours(1))),
            TokenInvalido.DeOutroEmissor => CriarToken(sessao.Subject, sessao.GetClaim("sessao"), chave, "outro-emissor", audiencia, agora, agora.AddHours(1)),
            TokenInvalido.ParaOutraAudiencia => CriarToken(sessao.Subject, sessao.GetClaim("sessao"), chave, emissor, "outra-audiencia", agora, agora.AddHours(1)),
            TokenInvalido.SemExpiracao => CriarToken(sessao.Subject, sessao.GetClaim("sessao"), chave, emissor, audiencia, agora, expiraEm: null),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo)),
        };
    }

    private static string CriarTokenValido(JsonWebToken sessao) => CriarTokenValido(sessao, sessao.GetClaim("sessao"));

    private static string CriarTokenValido(JsonWebToken sessao, Claim? versao) =>
        CriarToken(
            sessao.Subject,
            versao,
            Convert.FromBase64String(ApiFactory.ChaveDeAssinatura),
            sessao.Issuer,
            sessao.Audiences.Single(),
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1));

    private static string SemAssinatura(string token)
    {
        var cabecalho = Base64UrlEncoder.Encode("""{"alg":"none","typ":"JWT"}""");
        return $"{cabecalho}.{token.Split('.')[1]}.";
    }

    private static string CriarToken(string contaId, Claim? versao, byte[] chave, string emissor, string audiencia, DateTime emitidoEm, DateTime? expiraEm)
    {
        Claim[] claims =
        [
            new Claim(JwtRegisteredClaimNames.Sub, contaId),
            new Claim("tenant_id", contaId),
            new Claim("permission", "Quadro.Gerenciar"),
        ];

        return new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false }.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = emissor,
            Audience = audiencia,
            Subject = new ClaimsIdentity(versao is null ? claims : [.. claims, versao]),
            IssuedAt = emitidoEm,
            NotBefore = emitidoEm,
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(chave),
                SecurityAlgorithms.HmacSha256),
        });
    }

    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex ParametroDeRota();
}
