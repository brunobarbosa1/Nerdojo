using System.Text.RegularExpressions;
using Dapper;
using Npgsql;
using NUnit.Framework;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

public static partial class TenantIsolationAssertions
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

        Assert.That(views, Is.Not.Empty, $"The schema {schema} has no views, so there is nothing to check.");

        var unfiltered = views
            .Where(view => !TenantFilter().IsMatch(view.Definition))
            .Select(view => $"{schema}.{view.Name}")
            .ToList();

        Assert.That(
            unfiltered,
            Is.Empty,
            "These views do not filter by tenant. Add: WHERE tenant_id = current_setting('app.tenant_id')::uuid");
    }

    public static async Task AssertEveryViewIsEmptyForAnotherTenantAsync(string connectionString, string schema)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        var tables = (await connection.QueryAsync<string>(
            "SELECT tablename FROM pg_tables WHERE schemaname = @Schema",
            new { Schema = schema })).ToList();
        var emptyTables = new List<string>();
        foreach (var table in tables)
        {
            if (await connection.ExecuteScalarAsync<long>($"SELECT count(*) FROM \"{schema}\".\"{table}\"") == 0)
            {
                emptyTables.Add($"{schema}.{table}");
            }
        }

        Assert.That(tables, Is.Not.Empty, $"The schema {schema} has no tables, so there is nothing to check.");
        Assert.That(emptyTables, Is.Empty, "Store rows in every table before calling this assertion: a view over an empty table proves nothing.");

        await connection.ExecuteAsync(
            "SELECT set_config('app.tenant_id', @TenantId, false)",
            new { TenantId = Guid.NewGuid().ToString() });

        var views = (await connection.QueryAsync<string>(
            "SELECT viewname FROM pg_views WHERE schemaname = @Schema",
            new { Schema = schema })).ToList();
        Assert.That(views, Is.Not.Empty, $"The schema {schema} has no views, so there is nothing to check.");

        var leakingViews = new List<string>();
        foreach (var view in views)
        {
            if (await connection.ExecuteScalarAsync<long>($"SELECT count(*) FROM \"{schema}\".\"{view}\"") > 0)
            {
                leakingViews.Add($"{schema}.{view}");
            }
        }

        Assert.That(leakingViews, Is.Empty, "These views return rows of another tenant.");
    }

    public static async Task AssertEveryTableHasTenantIdAsync(string connectionString, string schema)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        var tableCount = await connection.ExecuteScalarAsync<long>(
            """
            SELECT count(*)
            FROM information_schema.tables
            WHERE table_schema = @Schema
              AND table_type = 'BASE TABLE'
            """,
            new { Schema = schema });
        Assert.That(tableCount, Is.Positive, $"The schema {schema} has no tables, so there is nothing to check.");

        var tablesWithoutTenantId = (await connection.QueryAsync<string>(
            """
            SELECT table_info.table_name
            FROM information_schema.tables AS table_info
            WHERE table_info.table_schema = @Schema
              AND table_info.table_type = 'BASE TABLE'
              AND NOT EXISTS (
                  SELECT 1
                  FROM information_schema.columns AS column_info
                  WHERE column_info.table_schema = table_info.table_schema
                    AND column_info.table_name = table_info.table_name
                    AND column_info.column_name = 'tenant_id'
                    AND column_info.data_type = 'uuid'
                    AND column_info.is_nullable = 'NO')
            ORDER BY table_info.table_name
            """,
            new { Schema = schema }))
            .Select(table => $"{schema}.{table}")
            .ToList();

        Assert.That(
            tablesWithoutTenantId,
            Is.Empty,
            "These tables have no tenant_id uuid NOT NULL column. Every table of a tenant-scoped module needs one, owned tables included.");
    }

    public static async Task AssertEveryUniqueIndexStartsWithTenantIdAsync(string connectionString, string schema)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        var uniqueIndexesNotStartingWithTenantId = (await connection.QueryAsync<string>(
            """
            SELECT index_class.relname
            FROM pg_index AS index_info
            JOIN pg_class AS index_class ON index_class.oid = index_info.indexrelid
            JOIN pg_class AS table_class ON table_class.oid = index_info.indrelid
            JOIN pg_namespace AS namespace_info ON namespace_info.oid = table_class.relnamespace
            LEFT JOIN pg_attribute AS first_column
                ON first_column.attrelid = table_class.oid
               AND first_column.attnum = index_info.indkey[0]
            WHERE namespace_info.nspname = @Schema
              AND index_info.indisunique
              AND NOT index_info.indisprimary
              AND first_column.attname IS DISTINCT FROM 'tenant_id'
            ORDER BY index_class.relname
            """,
            new { Schema = schema }))
            .Select(index => $"{schema}.{index}")
            .ToList();

        Assert.That(
            uniqueIndexesNotStartingWithTenantId,
            Is.Empty,
            "These unique indexes do not start with tenant_id, so uniqueness would cross accounts. Use (tenant_id, ...).");
    }

    [GeneratedRegex(@"tenant_id\s*=\s*\(*\s*current_setting\('app\.tenant_id'")]
    private static partial Regex TenantFilter();
}
