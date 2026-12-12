using Service.Kanban.Study.BuildingBlocks.Application;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;
using Microsoft.Extensions.Options;

namespace Service.Kanban.Study.API.Configuration.Modules;

internal sealed class ModulesHostedService(
    IConfiguration configuration,
    IExecutionContextAccessor executionContextAccessor,
    IOptions<ContasOptions> contasOptions,
    ILoggerFactory loggerFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (configuration.GetValue<bool>("Database:MigrateOnStartup"))
        {
            await ModulesConfiguration.MigrateDatabaseAsync(configuration, loggerFactory, cancellationToken);
        }

        await ModulesConfiguration.InitializeModulesAsync(
            new ModuleStartupContext(
                ModulesConfiguration.GetConnectionString(configuration),
                executionContextAccessor,
                loggerFactory),
            contasOptions.Value,
            cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => ModulesConfiguration.StopModulesAsync(cancellationToken);
}
