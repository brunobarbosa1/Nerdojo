using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Contas.Application.Contracts;
using Service.Kanban.Study.Modules.Contas.Infrastructure;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Configuration;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;
using Service.Kanban.Study.Modules.Quadro.Application.Contracts;
using Service.Kanban.Study.Modules.Quadro.Infrastructure;
using Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace Service.Kanban.Study.API.Configuration.Modules;

internal static class ModulesConfiguration
{
    public static IReadOnlyList<MigrationScript> MigrationScripts { get; } =
    [
        .. ContasStartup.MigrationScripts,
        .. QuadroStartup.MigrationScripts,
    ];

    public static IServiceCollection AddModules(this IServiceCollection services)
    {
        services.AddSingleton<IContasModule, ContasModule>();
        services.AddSingleton<IQuadroModule, QuadroModule>();

        services.AddSingleton<IValidateOptions<ContasOptions>, ContasOptionsValidator>();
        services.AddOptions<ContasOptions>()
            .Configure<IConfiguration>((options, configuration) =>
            {
                options.UrlPublica = configuration[ContasOptionsValidator.UrlPublicaSetting] ?? string.Empty;
                options.CertificadoDasChaves = configuration[ContasOptionsValidator.CertificadoDasChavesSetting] ?? string.Empty;
                configuration.GetSection(ContasOptionsValidator.EmailSection).Bind(options.Smtp);
            })
            .ValidateOnStart();
        services.AddHostedService<ModulesHostedService>();

        return services;
    }

    public static async Task InitializeModulesAsync(
        ModuleStartupContext context,
        ContasOptions contasOptions,
        CancellationToken cancellationToken)
    {
        ContasStartup.Initialize(context, contasOptions);
        QuadroStartup.Initialize(context);

        await ContasStartup.StartSendingEmailsAsync(cancellationToken);
    }

    public static async Task StopModulesAsync(CancellationToken cancellationToken)
    {
        await ContasStartup.StopAsync(cancellationToken);
        await QuadroStartup.StopAsync();
    }

    public static async Task MigrateDatabaseAsync(
        IConfiguration configuration,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken = default)
    {
        await DatabaseMigrator.MigrateAsync(
            GetConnectionString(configuration),
            MigrationScripts,
            loggerFactory.CreateLogger(nameof(DatabaseMigrator)),
            cancellationToken);
    }

    public static string GetConnectionString(IConfiguration configuration) =>
        configuration.GetConnectionString("Database") is { Length: > 0 } connectionString
            ? connectionString
            : throw new InvalidOperationException("Connection string 'Database' is not configured.");
}
