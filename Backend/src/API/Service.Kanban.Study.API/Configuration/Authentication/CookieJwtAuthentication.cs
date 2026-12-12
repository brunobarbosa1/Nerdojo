using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Service.Kanban.Study.API.Configuration.Authentication;

internal static class CookieJwtAuthentication
{
    public static IServiceCollection AddCookieJwtAuthentication(this IServiceCollection services)
    {
        services.AddOptions<AccessTokenOptions>()
            .BindConfiguration(AccessTokenOptions.SectionName)
            .Validate(
                options => options.IsValid,
                $"{AccessTokenOptions.SectionName} needs Issuer, Audience and a Base64 SigningKey of at least {AccessTokenOptions.MinimumSigningKeyBytes} random bytes.")
            .ValidateOnStart();

        services.AddSingleton(serviceProvider => new AccessTokenSession(
            serviceProvider.GetRequiredService<IOptions<AccessTokenOptions>>(),
            serviceProvider.GetRequiredService<IWebHostEnvironment>()));

        services.AddMemoryCache();
        services.AddSingleton<SessoesVigentes>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<AccessTokenOptions>>((jwtBearer, accessToken) =>
            {
                jwtBearer.MapInboundClaims = false;
                jwtBearer.IncludeErrorDetails = false;
                jwtBearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = accessToken.Value.Issuer,
                    ValidAudience = accessToken.Value.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(accessToken.Value.SigningKeyBytes),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = JwtRegisteredClaimNames.Sub,
                };
                jwtBearer.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var session = context.HttpContext.RequestServices.GetRequiredService<AccessTokenSession>();
                        context.Token = context.Request.Cookies[session.CookieName];
                        if (string.IsNullOrEmpty(context.Token))
                        {
                            context.NoResult();
                        }

                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        var sessoesVigentes = context.HttpContext.RequestServices.GetRequiredService<SessoesVigentes>();
                        if (!await sessoesVigentes.ContemAsync(context.Principal, context.HttpContext.RequestAborted))
                        {
                            context.Fail("A sessão foi encerrada.");
                        }
                    },
                };
            });

        return services;
    }
}
