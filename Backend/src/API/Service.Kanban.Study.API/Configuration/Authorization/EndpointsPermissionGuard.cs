using Microsoft.AspNetCore.Authorization;

namespace Service.Kanban.Study.API.Configuration.Authorization;

/// Fails at startup if any endpoint (controller action or mapped route) has neither [HasPermission(...)]
/// nor [AllowAnonymous] (replaces the original AuthorizationChecker.CheckAllEndpoints).
internal static class EndpointsPermissionGuard
{
    public static void EnsureEveryEndpointRequiresPermission(this IEndpointRouteBuilder endpoints)
    {
        var unprotected = endpoints.DataSources
            .SelectMany(dataSource => dataSource.Endpoints)
            .OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.Metadata.GetMetadata<HasPermissionAttribute>() is null
                && endpoint.Metadata.GetMetadata<IAllowAnonymous>() is null)
            .Select(endpoint => endpoint.DisplayName ?? endpoint.RoutePattern.RawText ?? "?")
            .ToList();

        if (unprotected.Count > 0)
        {
            throw new InvalidOperationException(
                "Every action must have [HasPermission(...)] or [AllowAnonymous]. Unprotected: " + string.Join(", ", unprotected));
        }
    }
}
