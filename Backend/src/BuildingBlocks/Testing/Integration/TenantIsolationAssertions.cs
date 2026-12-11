using Dapper;
using Npgsql;
using NUnit.Framework;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

public static class TenantIsolationAssertions
{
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
