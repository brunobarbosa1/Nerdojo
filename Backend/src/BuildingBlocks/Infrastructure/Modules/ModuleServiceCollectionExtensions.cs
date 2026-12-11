using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.InternalCommands;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Outbox;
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
    /// Builds everything a module needs in its own composition root (ADR 0016), by convention:
    /// - host-provided services (logging, execution context, events bus, e-mail) and the tenant context;
    /// - write model (TContext) and read model (ISqlConnectionFactory) over the same PostgreSQL database;
    /// - command pipeline, unit of work, domain events dispatching, outbox, inbox, internal commands;
    /// - all handlers and validators of the Application assembly;
    /// - all implementations of Domain/Application interfaces (repositories, domain services, ports).
    public static IServiceCollection AddModuleInfrastructure<TContext>(
        this IServiceCollection services,
        ModuleDescriptor module,
        ModuleStartupContext context,
        IReadOnlyCollection<Type> subscribedIntegrationEvents)
        where TContext : ModuleDbContext
    {
        services.AddSingleton(module);
        services.AddSingleton(context.ProcessingOptions);
        services.AddSingleton(context.ExecutionContextAccessor);
        services.AddSingleton<ITenantContext, AmbientTenantContext>();
        services.AddSingleton(context.EventsBus);
        services.AddSingleton(context.EmailSender);
        services.AddSingleton(context.LoggerFactory);
        services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));

        services.AddSingleton(_ => NpgsqlDataSource.Create(context.ConnectionString));
        services.AddDbContext<TContext>(options => options
            .UseNpgsql(context.ConnectionString)
            .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning)));
        services.AddScoped<DbContext>(serviceProvider => serviceProvider.GetRequiredService<TContext>());
        services.AddScoped<ISqlConnectionFactory, SqlConnectionFactory>();

        services.AddScoped<IDomainEventsAccessor, DomainEventsAccessor>();
        services.AddScoped<IDomainEventsDispatcher, DomainEventsDispatcher>();
        services.AddScoped<IOutbox, OutboxAccessor>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICommandsScheduler, CommandsScheduler>();
        services.AddScoped<CommandProcessingPipeline>();
        services.AddSingleton(new DomainNotificationsRegistry(module.ApplicationAssembly));
        services.AddSingleton(new IntegrationEventsRegistry(subscribedIntegrationEvents));
        services.AddScoped<InboxWriter>();
        services.AddScoped<OutboxProcessor>();
        services.AddScoped<InboxProcessor>();
        services.AddScoped<InternalCommandsProcessor>();

        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(ICommandHandler<>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(ICommandHandler<,>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(IQueryHandler<,>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(IDomainEventHandler<>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(INotificationHandler<>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(IIntegrationEventHandler<>));
        services.AddClosedGenericImplementations(module.ApplicationAssembly, typeof(IValidator<>));

        services.AddImplementationsOfInterfacesDeclaredIn(module.ApplicationAssembly, module.DomainAssembly);
        services.AddImplementationsOfInterfacesDeclaredIn(
            module.InfrastructureAssembly,
            module.DomainAssembly,
            module.ApplicationAssembly);

        return services;
    }
}
