using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Service.Kanban.Study.Modules.Catalog.IntegrationEvents;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.ProductDiscontinued;

internal sealed class ProductDiscontinuedNotificationHandler(IEventsBus eventsBus)
    : INotificationHandler<ProductDiscontinuedNotification>
{
    public async Task Handle(ProductDiscontinuedNotification notification, CancellationToken cancellationToken)
    {
        await eventsBus.Publish(
            new ProductDiscontinuedIntegrationEvent(
                notification.Id,
                notification.DomainEvent.OccurredOn,
                notification.DomainEvent.ProductId.Value),
            cancellationToken);
    }
}
