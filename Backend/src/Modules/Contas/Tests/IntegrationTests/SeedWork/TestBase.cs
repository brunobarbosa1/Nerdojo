using Service.Kanban.Study.BuildingBlocks.Application.Emails;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Contas.Application.Contracts;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using ContasModuleFacade = Service.Kanban.Study.Modules.Contas.Infrastructure.ContasModule;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public abstract class TestBase
{
    protected IContasModule ContasModule { get; private set; } = null!;

    protected ExecutionContextMock ExecutionContext { get; private set; } = null!;

    [SetUp]
    public async Task BeforeEachTest()
    {
        await ContasDatabase.Database.TruncateSchemasAsync(ContasStartup.Schema);

        ExecutionContext = new ExecutionContextMock(Guid.NewGuid());

        ContasStartup.Initialize(new ModuleStartupContext(
            ContasDatabase.Database.ConnectionString,
            ExecutionContext,
            NullLoggerFactory.Instance,
            new EventsBusMock(),
            Substitute.For<IEmailSender>(),
            ModuleProcessingOptions.Disabled));

        ContasModule = new ContasModuleFacade();
    }

    [TearDown]
    public async Task AfterEachTest()
    {
        await ContasStartup.StopAsync();
        SystemClock.Reset();
    }
}
