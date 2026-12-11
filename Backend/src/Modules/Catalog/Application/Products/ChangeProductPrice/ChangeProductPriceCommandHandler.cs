using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Catalog.Domain.Products;
using Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.ChangeProductPrice;

internal sealed class ChangeProductPriceCommandHandler(IProductRepository productRepository)
    : ICommandHandler<ChangeProductPriceCommand>
{
    public async Task Handle(ChangeProductPriceCommand command, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(new ProductId(command.ProductId), cancellationToken);

        product.ChangePrice(Money.Of(command.PriceAmount, command.PriceCurrency));
    }
}
