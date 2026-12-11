using Microsoft.AspNetCore.Authorization;

namespace Service.Kanban.Study.API.Configuration.Authorization;

/// Requires the "permission" claim with the given value (ADR 0026). Use on every controller action:
/// <c>[HasPermission(CatalogPermissions.CreateProduct)]</c>. Permissions, never roles.
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission)
        : base(PermissionAuthorization.PolicyFor(permission))
    {
        Permission = permission;
    }

    public string Permission { get; }
}
