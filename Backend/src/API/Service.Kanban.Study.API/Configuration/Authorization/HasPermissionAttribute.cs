using Microsoft.AspNetCore.Authorization;

namespace Service.Kanban.Study.API.Configuration.Authorization;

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
