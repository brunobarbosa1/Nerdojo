namespace Service.Kanban.Study.API.Modules.Catalog.Products;

public sealed record ChangeProductPriceRequest(decimal PriceAmount, string PriceCurrency);
