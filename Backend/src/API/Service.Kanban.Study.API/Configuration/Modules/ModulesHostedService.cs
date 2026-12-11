using Service.Kanban.Study.BuildingBlocks.Application;
using Service.Kanban.Study.BuildingBlocks.Application.Emails;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

namespace Service.Kanban.Study.API.Configuration.Modules;

/// Migrates (when configured) and initializes every module before the server accepts requests;
/// stops background processing on shutdown.
internal sealed class ModulesHostedService(
    IConfiguration configuration,
    IExecutionContextAccessor executionContextAccessor,
    ILoggerFactory loggerFactory,
    IEventsBus eventsBus,
    IEmailSender emailSender) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (configuration.GetValue<bool>("Database:MigrateOnStartup"))
        {
            await ModulesConfiguration.MigrateDatabaseAsync(configuration, loggerFactory, cancellationToken);
        }

        ModulesConfiguration.InitializeModules(new ModuleStartupContext(
            ModulesConfiguration.GetConnectionString(configuration),
            executionContextAccessor,
            loggerFactory,
            eventsBus,
            emailSender,
            ModuleProcessingOptions.Default));
    }

    public Task StopAsync(CancellationToken cancellationToken) => ModulesConfiguration.StopModulesAsync();
}
