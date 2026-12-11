using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace Service.Kanban.Study.API.Configuration.Authorization;

internal static class PermissionAuthorization
{
    public const string ClaimType = "permission";

    private const string PolicyPrefix = "Permission:";

    public static IServiceCollection AddPermissionBasedAuthorization(this IServiceCollection services)
    {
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
