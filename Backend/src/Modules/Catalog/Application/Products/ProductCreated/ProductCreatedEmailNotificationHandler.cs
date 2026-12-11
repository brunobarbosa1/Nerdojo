using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.Modules.Catalog.Application.Products.SendProductCreatedEmail;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.ProductCreated;

/// Schedules an internal command instead of doing the work here (ADR 0020):
/// the e-mail is sent later, in its own transaction, with retries.
internal sealed class ProductCreatedEmailNotificationHandler(ICommandsScheduler commandsScheduler)
    : INotificationHandler<ProductCreatedNotification>
{
    public async Task Handle(ProductCreatedNotification notification, CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        await commandsScheduler.EnqueueAsync(
            new SendProductCreatedEmailCommand(Guid.NewGuid(), domainEvent.ProductId.Value, domainEvent.Sku, domainEvent.Name),
            cancellationToken);
    }
}
