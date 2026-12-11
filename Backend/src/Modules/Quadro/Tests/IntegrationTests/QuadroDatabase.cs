using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;

namespace Service.Kanban.Study.Modules.Quadro.IntegrationTests;

[SetUpFixture]
public sealed class QuadroDatabase
{
    private static PostgresTestDatabase? _database;

    public static PostgresTestDatabase Database =>
        _database ?? throw new InvalidOperationException("Database not started.");

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        _database = await PostgresTestDatabase.StartAsync(QuadroStartup.MigrationScripts);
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
