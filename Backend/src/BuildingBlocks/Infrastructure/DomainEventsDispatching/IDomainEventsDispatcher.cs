namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;

internal interface IDomainEventsDispatcher
{
    Task DispatchEventsAsync(CancellationToken cancellationToken);
}
