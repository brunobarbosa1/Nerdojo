using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Catalog.Domain.Products;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.DiscontinueProduct;

internal sealed class DiscontinueProductCommandHandler(IProductRepository productRepository)
    : ICommandHandler<DiscontinueProductCommand>
{
    public async Task Handle(DiscontinueProductCommand command, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(new ProductId(command.ProductId), cancellationToken);

        product.Discontinue();
    }
}
