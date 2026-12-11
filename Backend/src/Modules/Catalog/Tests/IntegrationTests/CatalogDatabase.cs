using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Catalog.Infrastructure.Configuration;

namespace Service.Kanban.Study.Modules.Catalog.IntegrationTests;

/// One PostgreSQL container for the whole test assembly, migrated with the module's scripts.
[SetUpFixture]
public sealed class CatalogDatabase
{
    private static PostgresTestDatabase? _database;

    public static PostgresTestDatabase Database =>
        _database ?? throw new InvalidOperationException("Database not started.");

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        _database = await PostgresTestDatabase.StartAsync(CatalogStartup.MigrationScripts);
    }

    [OneTimeTearDown]
    public async Task StopAsync()
    {
        if (_database is not null)
        {
            await _database.DisposeAsync();
        }
    }
}
