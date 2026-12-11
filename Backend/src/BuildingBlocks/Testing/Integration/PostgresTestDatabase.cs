using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Dapper;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

/// A real PostgreSQL in Docker (Testcontainers), migrated with the module's own scripts.
/// Integration tests never mock the database: it is a dependency we fully control (README §3.13).
public sealed class PostgresTestDatabase : IAsyncDisposable
{
    private const string Image = "postgres:17-alpine";

    private readonly PostgreSqlContainer _container;

    private PostgresTestDatabase(PostgreSqlContainer container)
    {
        _container = container;
    }

    public string ConnectionString => _container.GetConnectionString();

    public static async Task<PostgresTestDatabase> StartAsync(IEnumerable<MigrationScript> migrationScripts)
    {
        var container = new PostgreSqlBuilder(Image).Build();
        await container.StartAsync();

        var database = new PostgresTestDatabase(container);
        await DatabaseMigrator.MigrateAsync(database.ConnectionString, migrationScripts, NullLogger.Instance);

        return database;
    }

    /// Empties every table of the given schemas (keeps the structure). Call before each test.
    public async Task TruncateSchemasAsync(params string[] schemas)
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();

        var tables = (await connection.QueryAsync<string>(
            """
            SELECT format('%I.%I', schemaname, tablename)
            FROM pg_tables
            WHERE schemaname = ANY(@Schemas)
            """,
            new { Schemas = schemas })).ToList();

        if (tables.Count == 0)
        {
            return;
        }

        await connection.ExecuteAsync($"TRUNCATE {string.Join(", ", tables)} CASCADE");
    }

    public async ValueTask DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}
