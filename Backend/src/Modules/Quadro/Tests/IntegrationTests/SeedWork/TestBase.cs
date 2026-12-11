using Service.Kanban.Study.BuildingBlocks.Application.Emails;
using Service.Kanban.Study.BuildingBlocks.Domain;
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

    protected ExecutionContextMock ExecutionContext { get; private set; } = null!;

    [SetUp]
    public async Task BeforeEachTest()
    {
        await QuadroDatabase.Database.TruncateSchemasAsync(QuadroStartup.Schema);

        ExecutionContext = new ExecutionContextMock(Guid.NewGuid());

        QuadroStartup.Initialize(new ModuleStartupContext(
            QuadroDatabase.Database.ConnectionString,
            ExecutionContext,
            NullLoggerFactory.Instance,
            new EventsBusMock(),
            Substitute.For<IEmailSender>(),
            ModuleProcessingOptions.Disabled));

        TenantId = Guid.NewGuid();
        QuadroModule = TenantScopedFacade.Create<IQuadroModule>(new QuadroModuleFacade(), () => TenantId);
    }

    [TearDown]
    public async Task AfterEachTest()
    {
        await QuadroStartup.StopAsync();
        SystemClock.Reset();
    }

    protected void SwitchToTenant(Guid tenantId)
    {
        TenantId = tenantId;
    }

    protected static IQuadroModule QuadroModuleWithoutTenant() => new QuadroModuleFacade();
}
