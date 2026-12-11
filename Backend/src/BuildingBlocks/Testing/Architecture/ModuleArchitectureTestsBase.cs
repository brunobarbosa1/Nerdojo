using System.Reflection;
using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.BuildingBlocks.Domain;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using static Service.Kanban.Study.BuildingBlocks.Testing.Architecture.ArchitectureAssertions;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Architecture;

/// Every architecture and class-style rule of a module (ADR 0017, docs/conventions).
/// A module's ArchTests project only needs:
/// <c>public sealed class CatalogArchitectureTests : ModuleArchitectureTestsBase { }</c>
/// The module is discovered from the test assembly name. When a rule fails, the message names the rule
/// and the offending types: fix the code, never the rule (changing a rule requires an ADR).
public abstract class ModuleArchitectureTestsBase
{
    private static readonly string[] FrameworksForbiddenInDomain =
    [
        "Microsoft.EntityFrameworkCore",
        "Npgsql",
        "Dapper",
        "FluentValidation",
        "Microsoft.Extensions",
        "Microsoft.AspNetCore",
        "System.Text.Json",
        "Newtonsoft.Json",
    ];

    private static readonly string[] FrameworksForbiddenInApplication =
    [
        "Microsoft.EntityFrameworkCore",
        "Microsoft.AspNetCore",
    ];

    private ModuleAssemblies? _module;

    protected ModuleAssemblies Module => _module ??= ModuleAssemblies.FromModuleTestAssembly(GetType().Assembly);

    private IEnumerable<Type> DomainTypes => GetTypes(Module.Domain);

    private IEnumerable<Type> ApplicationTypes => GetTypes(Module.Application);

    private IEnumerable<Type> InfrastructureTypes => GetTypes(Module.Infrastructure);

    private IEnumerable<Type> EntityTypes => DomainTypes.Where(type => type.IsSubclassOf(typeof(Entity)));

    private IEnumerable<Type> AggregateRootTypes => EntityTypes.Where(type => typeof(IAggregateRoot).IsAssignableFrom(type));

    private IEnumerable<Type> ValueObjectTypes => DomainTypes.Where(type => type.IsSubclassOf(typeof(ValueObject)));

    private IEnumerable<Type> DomainEventTypes =>
        DomainTypes.Where(type => typeof(IDomainEvent).IsAssignableFrom(type) && type is { IsClass: true, IsAbstract: false });

    private IEnumerable<Type> CommandTypes =>
        ApplicationTypes.Where(type => type is { IsClass: true, IsAbstract: false }
            && (typeof(ICommand).IsAssignableFrom(type) || ImplementsOpenGeneric(type, typeof(ICommand<>))));

    private IEnumerable<Type> QueryTypes =>
        ApplicationTypes.Where(type => type is { IsClass: true, IsAbstract: false } && ImplementsOpenGeneric(type, typeof(IQuery<>)));

    // ---------------------------------------------------------------- Layers (ADR 0010)
    [Test]
    public void Domain_DoesNotDependOn_ApplicationOrInfrastructure() =>
        AssertNoDependency(
            [Module.Domain],
            [Module.Application.GetName().Name!, Module.Infrastructure.GetName().Name!],
            "Domain must not depend on Application or Infrastructure.");

    [Test]
    public void Domain_DoesNotDependOn_Frameworks() =>
        AssertNoDependency(
            [Module.Domain],
            FrameworksForbiddenInDomain,
            "Domain is persistence ignorant: no EF Core, Npgsql, Dapper, FluentValidation, Microsoft.Extensions, ASP.NET Core or JSON.");

    [Test]
    public void Application_DoesNotDependOn_Infrastructure() =>
        AssertNoDependency(
            [Module.Application],
            [Module.Infrastructure.GetName().Name!],
            "Application must not depend on Infrastructure.");

    [Test]
    public void Application_DoesNotDependOn_EntityFrameworkOrAspNetCore() =>
        AssertNoDependency(
            [Module.Application],
            FrameworksForbiddenInApplication,
            "Application uses Dapper for reads and repositories for writes; it never touches EF Core or HTTP.");

    [Test]
    public void IntegrationEvents_DoNotDependOn_ModuleInternals() =>
        AssertNoDependency(
            [Module.IntegrationEvents],
            [Module.Domain.GetName().Name!, Module.Application.GetName().Name!, Module.Infrastructure.GetName().Name!],
            "IntegrationEvents is the module's published language: primitives only, no Domain/Application/Infrastructure types.");

    // ---------------------------------------------------------------- Domain: entities and aggregates (ADR 0011, 0012)
    [Test]
    public void Entities_AreSealed() =>
        AssertNoFailingTypes(
            EntityTypes.Where(type => !type.IsSealed),
            "Entities and aggregate roots are sealed classes.");

    [Test]
    public void Entities_HavePrivateParameterlessConstructor() =>
        AssertNoFailingTypes(
            EntityTypes.Where(type => !type
                .GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic)
                .Any(constructor => constructor.IsPrivate && constructor.GetParameters().Length == 0)),
            "Entities have a private parameterless constructor (for EF Core only).");

    [Test]
    public void Entities_HaveOnlyPrivateConstructors() =>
        AssertNoFailingTypes(
            EntityTypes.Where(type => type
                .GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Any(constructor => !constructor.IsPrivate)),
            "Entities are created only through static factory methods named in the ubiquitous language.");

    [Test]
    public void Entities_HaveNoNonPrivateSetters() =>
        AssertNoFailingTypes(
            EntityTypes.Where(type => type
                .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                .Any(property => property.SetMethod is { IsPrivate: false })),
            "Entity state changes only through behavior methods: setters, when present, are private.");

    [Test]
    public void EntitiesThatAreNotAggregateRoots_HaveNoPublicMembers() =>
        AssertNoFailingTypes(
            EntityTypes
                .Where(type => !typeof(IAggregateRoot).IsAssignableFrom(type))
                .Where(type =>
                {
                    const BindingFlags flags = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
                    return type.GetFields(flags).Length > 0 || type.GetProperties(flags).Length > 0 || type.GetMethods(flags).Length > 0;
                }),
            "Child entities are reachable only through their aggregate root: members are internal or private.");

    [Test]
    public void Entities_DoNotReferenceOtherAggregateRoots()
    {
        var aggregateRoots = AggregateRootTypes.ToHashSet();

        AssertNoFailingTypes(
            EntityTypes.Where(type => type
                .GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Any(field => field.FieldType != type
                    && (aggregateRoots.Contains(field.FieldType) || field.FieldType.GenericTypeArguments.Any(aggregateRoots.Contains)))),
            "Aggregates reference other aggregates by typed id only, never by object reference.");
    }

    [Test]
    public void RepositoryInterfaces_ExistOnlyForAggregateRoots()
    {
        var aggregateRootNames = AggregateRootTypes.Select(type => type.Name).ToHashSet(StringComparer.Ordinal);

        AssertNoFailingTypes(
            DomainTypes.Where(type => type.Name.EndsWith("Repository", StringComparison.Ordinal)
                && (!type.IsInterface || !aggregateRootNames.Contains(type.Name[1..^"Repository".Length]))),
            "Repositories are interfaces named I{AggregateRoot}Repository, declared in Domain.");
    }

    // ---------------------------------------------------------------- Domain: value objects, ids, events, rules
    [Test]
    public void ValueObjects_AreSealedAndImmutable() =>
        AssertNoFailingTypes(
            ValueObjectTypes.Where(type => !type.IsSealed || !IsImmutable(type)),
            "Value objects are immutable sealed records.");

    [Test]
    public void ValueObjects_HaveOnlyPrivateConstructors() =>
        AssertNoFailingTypes(
            ValueObjectTypes.Where(type => type
                .GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Any(constructor => !constructor.IsPrivate)),
            "Value objects are created through a static factory (e.g. Money.Of) that checks their rules.");

    [Test]
    public void ValueObjects_HavePrivateConstructorWithParametersForTheirState() =>
        AssertNoFailingTypes(
            ValueObjectTypes.Where(type =>
            {
                var state = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                    .Select(property => property.Name.ToUpperInvariant())
                    .ToHashSet(StringComparer.Ordinal);

                return !type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Any(constructor =>
                    state.IsSubsetOf(constructor.GetParameters().Select(parameter => (parameter.Name ?? string.Empty).ToUpperInvariant())));
            }),
            "Value objects have a private constructor whose parameters match their public properties (EF Core binds it).");

    [Test]
    public void TypedIds_AreSealedAndNamedId() =>
        AssertNoFailingTypes(
            DomainTypes.Where(type => type.IsSubclassOf(typeof(TypedIdValueBase))
                && (!type.IsSealed || !type.Name.EndsWith("Id", StringComparison.Ordinal))),
            "Typed ids are sealed records named {Entity}Id.");

    [Test]
    public void DomainEvents_AreSealedImmutableAndNamedDomainEvent() =>
        AssertNoFailingTypes(
            DomainEventTypes.Where(type => !type.IsSealed || !IsImmutable(type) || !type.Name.EndsWith("DomainEvent", StringComparison.Ordinal)),
            "Domain events are immutable sealed records named {Fact}DomainEvent, in past tense.");

    [Test]
    public void BusinessRules_AreSealedNamedRuleAndNotPubliclyConstructible() =>
        AssertNoFailingTypes(
            DomainTypes.Where(type => typeof(IBusinessRule).IsAssignableFrom(type) && type.IsClass
                && (!type.IsSealed
                    || !type.Name.EndsWith("Rule", StringComparison.Ordinal)
                    || type.GetConstructors(BindingFlags.Instance | BindingFlags.Public).Length > 0)),
            "Business rules are sealed classes named {Invariant}Rule with an internal constructor.");

    // ---------------------------------------------------------------- Application (ADR 0007, 0019, 0020, 0021)
    [Test]
    public void Commands_AreSealedImmutableAndNamedCommand() =>
        AssertNoFailingTypes(
            CommandTypes.Where(type => !type.IsSealed || !IsImmutable(type) || !type.Name.EndsWith("Command", StringComparison.Ordinal)),
            "Commands are immutable sealed records named {Action}Command.");

    [Test]
    public void InternalCommands_AreNotPublic() =>
        AssertNoFailingTypes(
            CommandTypes.Where(type => type.IsSubclassOf(typeof(InternalCommandBase)) && IsPublic(type)),
            "Internal commands are internal: only the module itself schedules them.");

    [Test]
    public void Queries_AreSealedImmutableAndNamedQuery() =>
        AssertNoFailingTypes(
            QueryTypes.Where(type => !type.IsSealed || !IsImmutable(type) || !type.Name.EndsWith("Query", StringComparison.Ordinal)),
            "Queries are immutable sealed records named Get{Something}Query.");

    [Test]
    public void CommandHandlers_AreInternalSealedAndNamedCommandHandler() =>
        AssertHandlers([typeof(ICommandHandler<>), typeof(ICommandHandler<,>)], "CommandHandler");

    [Test]
    public void QueryHandlers_AreInternalSealedAndNamedQueryHandler() =>
        AssertHandlers([typeof(IQueryHandler<,>)], "QueryHandler");

    [Test]
    public void DomainEventHandlers_AreInternalSealedAndNamedDomainEventHandler() =>
        AssertHandlers([typeof(IDomainEventHandler<>)], "DomainEventHandler");

    [Test]
    public void NotificationHandlers_AreInternalSealedAndNamedNotificationHandler() =>
        AssertHandlers([typeof(INotificationHandler<>)], "NotificationHandler");

    [Test]
    public void IntegrationEventHandlers_AreInternalSealedAndNamedIntegrationEventHandler() =>
        AssertHandlers([typeof(IIntegrationEventHandler<>)], "IntegrationEventHandler");

    [Test]
    public void Validators_AreInternalSealedAndNamedValidator() =>
        AssertHandlers([typeof(IValidator<>)], "Validator");

    [Test]
    public void Notifications_AreInternalSealedAndNamedNotification() =>
        AssertNoFailingTypes(
            ApplicationTypes.Where(type => type is { IsClass: true, IsAbstract: false }
                && ImplementsOpenGeneric(type, typeof(IDomainEventNotification<>))
                && (IsPublic(type) || !type.IsSealed || !type.Name.EndsWith("Notification", StringComparison.Ordinal))),
            "Notifications are internal sealed records named {DomainEvent without suffix}Notification.");

    // ---------------------------------------------------------------- Infrastructure
    [Test]
    public void Repositories_AreInternalSealed() =>
        AssertNoFailingTypes(
            InfrastructureTypes.Where(type => type.IsClass && type.Name.EndsWith("Repository", StringComparison.Ordinal)
                && (IsPublic(type) || !type.IsSealed)),
            "Repository implementations are internal sealed classes.");

    [Test]
    public void EntityTypeConfigurations_AreInternalSealedAndNamedEntityTypeConfiguration() =>
        AssertNoFailingTypes(
            InfrastructureTypes.Where(type => type.IsClass && ImplementsOpenGeneric(type, typeof(IEntityTypeConfiguration<>))
                && (IsPublic(type) || !type.IsSealed || !type.Name.EndsWith("EntityTypeConfiguration", StringComparison.Ordinal))),
            "EF Core configurations are internal sealed classes named {Entity}EntityTypeConfiguration.");

    // ---------------------------------------------------------------- Integration events (ADR 0014)
    [Test]
    public void IntegrationEvents_AreSealedImmutableAndNamedIntegrationEvent() =>
        AssertNoFailingTypes(
            GetTypes(Module.IntegrationEvents).Where(type => type.IsSubclassOf(typeof(IntegrationEvent))
                && (!type.IsSealed || !IsImmutable(type) || !type.Name.EndsWith("IntegrationEvent", StringComparison.Ordinal))),
            "Integration events are immutable sealed records named {Fact}IntegrationEvent.");

    private void AssertHandlers(Type[] openGenericInterfaces, string suffix) =>
        AssertNoFailingTypes(
            ApplicationTypes.Where(type => type is { IsClass: true, IsAbstract: false }
                && openGenericInterfaces.Any(openGeneric => ImplementsOpenGeneric(type, openGeneric))
                && (IsPublic(type) || !type.IsSealed || !type.Name.EndsWith(suffix, StringComparison.Ordinal))),
            $"Classes implementing {string.Join(" / ", openGenericInterfaces.Select(type => type.Name))} are internal sealed and named ...{suffix}.");
}
