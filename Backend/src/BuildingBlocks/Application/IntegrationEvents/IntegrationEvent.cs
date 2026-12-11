namespace Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;

/// Contract published by a module to the others (ADR 0014). Lives in the module's IntegrationEvents
/// project, the only project other modules may reference. Use only primitives (no domain types).
/// <c>public sealed record ProductCreatedIntegrationEvent(Guid Id, DateTime OccurredOn, Guid ProductId) : IntegrationEvent(Id, OccurredOn);</c>.
public abstract record IntegrationEvent(Guid Id, DateTime OccurredOn);
