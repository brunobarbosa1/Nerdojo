using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

public static class ModuleServiceCollectionExtensions
{
    public static IServiceCollection AddModuleInfrastructure<TContext>(
        this IServiceCollection services,
        ModuleDescriptor module,
        ModuleStartupContext context,
        ModuleConnectionPools connectionPools)
        where TContext : ModuleDbContext
    {
        services.AddSingleton(module);
        services.AddSingleton(context.ExecutionContextAccessor);
        services.AddSingleton<ITenantContext, AmbientTenantContext>();
        services.AddSingleton(context.LoggerFactory);
        services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));

        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionPools.ReadConnectionString(context.ConnectionString, module)));
        services.AddDbContext<TContext>(options => options
            .UseNpgsql(connectionPools.WriteConnectionString(context.ConnectionString, module))
            .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning)));
        services.AddScoped<DbContext>(serviceProvider => serviceProvider.GetRequiredService<TContext>());
        services.AddScoped<ISqlConnectionFactory, SqlConnectionFactory>();

        services.AddScoped<IDomainEventsAccessor, DomainEventsAccessor>();
        services.AddScoped<IDomainEventsDispatcher, DomainEventsDispatcher>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<AfterCommitActions>();
        services.AddScoped<IAfterCommitActions>(serviceProvider => serviceProvider.GetRequiredService<AfterCommitActions>());
        services.AddScoped<CommandProcessingPipeline>();

        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(ICommandHandler<>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(ICommandHandler<,>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(IQueryHandler<,>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(IDomainEventHandler<>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(IValidator<>));

        services.AddImplementationsOfInterfacesDeclaredIn(module.ApplicationAssembly, module.DomainAssembly);
        services.AddImplementationsOfInterfacesDeclaredIn(
            module.InfrastructureAssembly,
            module.DomainAssembly,
            module.ApplicationAssembly);

        return services;
    }
}
