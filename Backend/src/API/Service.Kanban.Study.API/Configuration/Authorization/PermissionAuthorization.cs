using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace Service.Kanban.Study.API.Configuration.Authorization;

/// Permission-based authorization (ADR 0026): actions require permissions, never roles.
/// Permissions come from the "permission" claim of the JWT issued by any OIDC provider
/// (Keycloak, Entra ID, Auth0...) or, in development, by `dotnet user-jwts`.
internal static class PermissionAuthorization
{
    public const string ClaimType = "permission";

    private const string PolicyPrefix = "Permission:";

    public static IServiceCollection AddPermissionBasedAuthorization(this IServiceCollection services)
    {
        // Bearer options are bound from configuration: Authentication:Schemes:Bearer.
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddAuthorization();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

        return services;
    }

    public static string PolicyFor(string permission) => PolicyPrefix + permission;

    public static bool TryGetPermission(string policyName, out string permission)
    {
        if (policyName.StartsWith(PolicyPrefix, StringComparison.Ordinal))
        {
            permission = policyName[PolicyPrefix.Length..];
            return true;
        }

        permission = string.Empty;
        return false;
    }
}
