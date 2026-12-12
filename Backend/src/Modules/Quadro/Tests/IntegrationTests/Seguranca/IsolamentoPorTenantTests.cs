using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.CriarCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;
using Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;
using Service.Kanban.Study.Modules.Quadro.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Quadro.IntegrationTests.Seguranca;

[TestFixture]
public sealed class IsolamentoPorTenantTests : TestBase
{
    [Test]
    public void ExecutarQuery_SemTenant_LancaTenantNotResolvedException()
    {
        var quadroSemTenant = QuadroModuleWithoutTenant();

        Assert.ThrowsAsync<TenantNotResolvedException>(() => quadroSemTenant.ExecuteQueryAsync(new QueryQualquer()));
    }

    [Test]
    public void ExecutarCommand_SemTenant_LancaTenantNotResolvedException()
    {
        var quadroSemTenant = QuadroModuleWithoutTenant();

        Assert.ThrowsAsync<TenantNotResolvedException>(() => quadroSemTenant.ExecuteCommandAsync(new CommandQualquer()));
    }

    [Test]
    public void ExecutarCommandComRetorno_SemTenant_LancaTenantNotResolvedException()
    {
        var quadroSemTenant = QuadroModuleWithoutTenant();

        Assert.ThrowsAsync<TenantNotResolvedException>(() => quadroSemTenant.ExecuteCommandAsync(new CommandComRetornoQualquer()));
    }

    [Test]
    public async Task Views_DoSchemaQuadro_FiltramPorTenant()
    {
        await TenantIsolationAssertions.AssertEveryViewFiltersByTenantAsync(
            QuadroDatabase.Database.ConnectionString,
            QuadroStartup.Schema);
    }

    [Test]
    public async Task Views_DoSchemaQuadro_NaoMostramLinhasDeOutroTenant()
    {
        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", "Livro azul", [tagId], "Estudando"));

        await TenantIsolationAssertions.AssertEveryViewIsEmptyForAnotherTenantAsync(
            QuadroDatabase.Database.ConnectionString,
            QuadroStartup.Schema);
    }

    [Test]
    public async Task Tabelas_DoSchemaQuadro_TemTenantId()
    {
        await TenantIsolationAssertions.AssertEveryTableHasTenantIdAsync(
            QuadroDatabase.Database.ConnectionString,
            QuadroStartup.Schema);
    }

    [Test]
    public async Task IndicesUnicos_DoSchemaQuadro_ComecamPorTenantId()
    {
        await TenantIsolationAssertions.AssertEveryUniqueIndexStartsWithTenantIdAsync(
            QuadroDatabase.Database.ConnectionString,
            QuadroStartup.Schema);
    }

    private sealed record QueryQualquer : IQuery<int>;

    private sealed record CommandQualquer : CommandBase;

    private sealed record CommandComRetornoQualquer : CommandBase<Guid>;
}
