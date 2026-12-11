using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products.Rules;

public sealed class ProductSkuMustBeUniqueRule : IBusinessRule
{
    private readonly ISkuUniquenessChecker _skuUniquenessChecker;
    private readonly Sku _sku;

    internal ProductSkuMustBeUniqueRule(ISkuUniquenessChecker skuUniquenessChecker, Sku sku)
    {
        _skuUniquenessChecker = skuUniquenessChecker;
        _sku = sku;
    }

    public string Message => $"A product with SKU '{_sku.Value}' already exists.";

    public bool IsBroken() => !_skuUniquenessChecker.IsUnique(_sku);
}
