using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests;

[SetUpFixture]
public sealed class ContasApi
{
    private static PostgresTestDatabase? _database;
    private static ApiFactory? _factory;

    public static PostgresTestDatabase Database =>
        _database ?? throw new InvalidOperationException("Database not started.");

    public static ApiFactory Factory =>
        _factory ?? throw new InvalidOperationException("API not started.");

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        _database = await PostgresTestDatabase.StartAsync([]);
        _factory = new ApiFactory(_database.ConnectionString, ApiFactory.ChaveDeAssinatura);
        _factory.CreateClient().Dispose();
    }

    [OneTimeTearDown]
    public async Task StopAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        if (_database is not null)
        {
            await _database.DisposeAsync();
        }
    }
}
