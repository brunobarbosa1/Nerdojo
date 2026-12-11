using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;

namespace Service.Kanban.Study.API.Configuration.Tenancy;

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
