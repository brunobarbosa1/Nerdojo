using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Catalog.Domain.Products;
using Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.CreateProduct;

/// Command handlers orchestrate only: translate primitives to domain types, call the aggregate, use the repository.
/// No business logic here, no SaveChanges here (the pipeline commits).
internal sealed class CreateProductCommandHandler(
    IProductRepository productRepository,
    ISkuUniquenessChecker skuUniquenessChecker) : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = Product.Create(
            Sku.Of(command.Sku),
            command.Name,
            Money.Of(command.PriceAmount, command.PriceCurrency),
            skuUniquenessChecker);

        await productRepository.AddAsync(product, cancellationToken);

        return product.Id.Value;
    }
}
