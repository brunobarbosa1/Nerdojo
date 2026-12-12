using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Quadro.Application.Contracts;
using Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using QuadroModuleFacade = Service.Kanban.Study.Modules.Quadro.Infrastructure.QuadroModule;

namespace Service.Kanban.Study.Modules.Quadro.IntegrationTests.SeedWork;

public abstract class TestBase
{
    protected IQuadroModule QuadroModule { get; private set; } = null!;

    protected Guid TenantId { get; private set; }

    [SetUp]
    public async Task BeforeEachTest()
    {
        await QuadroDatabase.Database.TruncateSchemasAsync(QuadroStartup.Schema);

        QuadroStartup.Initialize(new ModuleStartupContext(
            QuadroDatabase.Database.ConnectionString,
            new ExecutionContextMock(Guid.NewGuid()),
            NullLoggerFactory.Instance));

        TenantId = Guid.NewGuid();
        QuadroModule = TenantScopedFacade.Create<IQuadroModule>(new QuadroModuleFacade(), () => TenantId);
    }

    [TearDown]
    public async Task AfterEachTest()
    {
        await QuadroStartup.StopAsync();
    }

    protected void SwitchToTenant(Guid tenantId)
    {
        TenantId = tenantId;
    }

    protected static IQuadroModule QuadroModuleWithoutTenant() => new QuadroModuleFacade();
}
