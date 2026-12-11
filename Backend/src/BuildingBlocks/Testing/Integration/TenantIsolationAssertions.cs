using Dapper;
using Npgsql;
using NUnit.Framework;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

/// Structural checks for tenant-scoped modules (ADR 0033). Call from the module's TenantIsolationTests.
public static class TenantIsolationAssertions
{
    /// Every v_* view of the schema must filter on the session tenant: current_setting('app.tenant_id').
    /// Views are the only read path of the read model, so this closes cross-tenant reads via Dapper.
    public static async Task AssertEveryViewFiltersByTenantAsync(string connectionString, string schema)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        var views = (await connection.QueryAsync<(string Name, string Definition)>(
            """
            SELECT viewname AS "Name", definition AS "Definition"
            FROM pg_views
            WHERE schemaname = @Schema
            """,
            new { Schema = schema })).ToList();

        var unfiltered = views
            .Where(view => !view.Definition.Contains("app.tenant_id", StringComparison.Ordinal))
            .Select(view => $"{schema}.{view.Name}")
            .ToList();

        Assert.That(
            unfiltered,
            Is.Empty,
            "These views do not filter by tenant. Add: WHERE tenant_id = current_setting('app.tenant_id')::uuid");
    }
}
