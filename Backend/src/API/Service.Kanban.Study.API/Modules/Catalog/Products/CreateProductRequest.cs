namespace Service.Kanban.Study.API.Modules.Catalog.Products;

public sealed record CreateProductRequest(string Sku, string Name, decimal PriceAmount, string PriceCurrency);
