using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;

namespace Service.Kanban.Study.API.Configuration.Tenancy;

/// Reads the tenant from the authenticated user's "tenant_id" claim and runs the rest of the request
/// as that tenant (ADR 0033). The tenant never comes from the route, the query string or the body.
/// No claim (anonymous or global user): the request runs without a tenant, and tenant-scoped
/// modules refuse it with 403 (TenantNotResolvedException).
internal sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public const string ClaimType = "tenant_id";

    public async Task InvokeAsync(HttpContext context)
    {
        var claim = context.User.FindFirst(ClaimType)?.Value;
        Guid? tenantId = Guid.TryParse(claim, out var parsed) ? parsed : null;

        using (TenantScope.Begin(tenantId))
        {
            await next(context);
        }
    }
}
