namespace Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;

/// Handles an integration event from another module, read from this module's inbox.
/// The handler should only enqueue an internal command (the only way to change state is a command).
/// Implementations are internal sealed classes named "...IntegrationEventHandler".
public interface IIntegrationEventHandler<in TIntegrationEvent>
    where TIntegrationEvent : IntegrationEvent
{
    Task Handle(TIntegrationEvent integrationEvent, CancellationToken cancellationToken);
}
