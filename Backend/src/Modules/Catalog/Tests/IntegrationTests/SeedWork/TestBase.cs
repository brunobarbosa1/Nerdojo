using Service.Kanban.Study.BuildingBlocks.Application.Emails;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Catalog.Application.Contracts;
using Service.Kanban.Study.Modules.Catalog.Infrastructure.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using CatalogModuleFacade = Service.Kanban.Study.Modules.Catalog.Infrastructure.CatalogModule;

namespace Service.Kanban.Study.Modules.Catalog.IntegrationTests.SeedWork;

/// Before each test: clean database, fresh mocks, fresh module (README §3.13).
/// Only dependencies we do not control are mocked: events bus (other modules) and e-mail.
/// Background processing is disabled; call ProcessBackgroundWorkAsync to run outbox/inbox/internal commands.
public abstract class TestBase
{
    protected ICatalogModule CatalogModule { get; private set; } = null!;

    /// Tenant every call to CatalogModule runs as (ADR 0033). Change it with SwitchToTenant.
    protected Guid TenantId { get; private set; }

    protected EventsBusMock EventsBus { get; private set; } = null!;

    protected IEmailSender EmailSender { get; private set; } = null!;

    protected ExecutionContextMock ExecutionContext { get; private set; } = null!;

    [SetUp]
    public async Task BeforeEachTest()
    {
        await CatalogDatabase.Database.TruncateSchemasAsync(CatalogStartup.Schema);

        EventsBus = new EventsBusMock();
        EmailSender = Substitute.For<IEmailSender>();
        ExecutionContext = new ExecutionContextMock(Guid.NewGuid());

        CatalogStartup.Initialize(new ModuleStartupContext(
            CatalogDatabase.Database.ConnectionString,
            ExecutionContext,
            NullLoggerFactory.Instance,
            EventsBus,
            EmailSender,
            ModuleProcessingOptions.Disabled));

        TenantId = Guid.NewGuid();
        CatalogModule = TenantScopedFacade.Create<ICatalogModule>(new CatalogModuleFacade(), () => TenantId);
    }

    [TearDown]
    public async Task AfterEachTest()
    {
        await CatalogStartup.StopAsync();
        SystemClock.Reset();
    }

    protected static Task ProcessBackgroundWorkAsync() => CatalogStartup.RunProcessingCycleAsync();

    /// From now on, CatalogModule calls run as another customer account.
    protected void SwitchToTenant(Guid tenantId)
    {
        TenantId = tenantId;
    }

    /// The facade without any tenant, as an anonymous request would reach it.
    protected static ICatalogModule CatalogModuleWithoutTenant() => new CatalogModuleFacade();
}
