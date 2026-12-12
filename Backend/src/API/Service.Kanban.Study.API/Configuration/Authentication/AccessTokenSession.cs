using System.Security.Claims;
using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.API.Configuration.Tenancy;
using Service.Kanban.Study.API.Modules.Quadro;
using Service.Kanban.Study.Modules.Contas.Application.Contas;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Service.Kanban.Study.API.Configuration.Authentication;

public sealed class AccessTokenSession
{
    public const string DevelopmentCookieName = "access_token";

    public const string VersionClaimType = "sessao";

    public const string HostOnlyCookieName = "__Host-access_token";

    private readonly AccessTokenOptions _options;
    private readonly IWebHostEnvironment _environment;
    private readonly JsonWebTokenHandler _tokenHandler = new();

    internal AccessTokenSession(IOptions<AccessTokenOptions> options, IWebHostEnvironment environment)
    {
        _options = options.Value;
        _environment = environment;
    }

    public string CookieName => _environment.IsDevelopment() ? DevelopmentCookieName : HostOnlyCookieName;

    public void Start(HttpResponse response, SessaoDaContaDto sessao)
    {
        var now = DateTime.UtcNow;
        var token = _tokenHandler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, sessao.ContaId.ToString()),
                new Claim(TenantResolutionMiddleware.ClaimType, sessao.ContaId.ToString()),
                new Claim(VersionClaimType, sessao.Versao),
                new Claim(PermissionAuthorization.ClaimType, QuadroPermissions.Gerenciar),
            ]),
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(AccessTokenOptions.Lifetime),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(_options.SigningKeyBytes),
                SecurityAlgorithms.HmacSha256),
        });

        response.Cookies.Append(CookieName, token, CookieOptions(now.Add(AccessTokenOptions.Lifetime)));
    }

    public void End(HttpResponse response)
    {
        response.Cookies.Delete(CookieName, CookieOptions(expires: null));
    }

    private CookieOptions CookieOptions(DateTime? expires) => new()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Strict,
        Secure = !_environment.IsDevelopment(),
        Path = "/",
        IsEssential = true,
        Expires = expires,
    };
}
