using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests;

[SetUpFixture]
public sealed class ContasApi
{
    private static PostgresTestDatabase? _database;
    private static ApiFactory? _factory;

    private static CaixaDeEntrada? _caixaDeEntrada;

    public static PostgresTestDatabase Database =>
        _database ?? throw new InvalidOperationException("Database not started.");

    public static ApiFactory Factory =>
        _factory ?? throw new InvalidOperationException("API not started.");

    public static RegistroDeLogs Logs { get; } = new();

    public static CaixaDeEntrada CaixaDeEntrada =>
        _caixaDeEntrada ?? throw new InvalidOperationException("Mail server not started.");

    public static async Task ReiniciarAsync(int maximoDeEmailsPorHora = 100_000, int? portaDoSmtp = null)
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        _factory = new ApiFactory(
            Database.ConnectionString,
            ApiFactory.ChaveDeAssinatura,
            configuracao: new Dictionary<string, string>
            {
                ["Email:MaximoPorHora"] = $"{maximoDeEmailsPorHora}",
                ["Email:Porta"] = $"{portaDoSmtp ?? CaixaDeEntrada.Porta}",
            });
        _factory.CreateClient().Dispose();
    }

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        Logs.Capturar();
        _database = await PostgresTestDatabase.StartAsync([]);
        _caixaDeEntrada = await SeedWork.CaixaDeEntrada.StartAsync();
        await ReiniciarAsync();
    }

    [OneTimeTearDown]
    public async Task StopAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        if (_caixaDeEntrada is not null)
        {
            await _caixaDeEntrada.DisposeAsync();
        }

        if (_database is not null)
        {
            await _database.DisposeAsync();
        }
    }
}
