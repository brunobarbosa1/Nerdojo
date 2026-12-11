namespace Service.Kanban.Study.Modules.Catalog.Application.Products.GetProductDetails;

public sealed class ProductDetailsDto
{
    public Guid Id { get; init; }

    public required string Sku { get; init; }

    public required string Name { get; init; }

    public decimal PriceAmount { get; init; }

    public required string PriceCurrency { get; init; }

    public required string Status { get; init; }

    public DateTime CreatedAt { get; init; }
}
