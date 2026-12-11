using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Emails;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.SendProductCreatedEmail;

internal sealed class SendProductCreatedEmailCommandHandler(IEmailSender emailSender)
    : ICommandHandler<SendProductCreatedEmailCommand>
{
    private const string CatalogManagersEmail = "catalog-managers@example.com";

    public async Task Handle(SendProductCreatedEmailCommand command, CancellationToken cancellationToken)
    {
        await emailSender.SendAsync(
            new EmailMessage(
                CatalogManagersEmail,
                $"New product: {command.Name}",
                $"Product {command.Name} (SKU {command.Sku}) was added to the catalog."),
            cancellationToken);
    }
}
