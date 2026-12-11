using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Service.Kanban.Study.Modules.Catalog.IntegrationEvents;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.ProductCreated;

/// Publishes the integration event. The notification id becomes the integration event id,
/// so a re-published event is deduplicated by the receivers' inbox.
internal sealed class ProductCreatedNotificationHandler(IEventsBus eventsBus)
    : INotificationHandler<ProductCreatedNotification>
{
    public async Task Handle(ProductCreatedNotification notification, CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        await eventsBus.Publish(
            new ProductCreatedIntegrationEvent(
                notification.Id,
                domainEvent.OccurredOn,
                domainEvent.ProductId.Value,
                domainEvent.Sku,
                domainEvent.Name,
                domainEvent.PriceAmount,
                domainEvent.PriceCurrency),
            cancellationToken);
    }
}
