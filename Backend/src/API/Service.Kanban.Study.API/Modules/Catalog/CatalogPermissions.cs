namespace Service.Kanban.Study.API.Modules.Catalog;

/// Permission names: {Module}.{Action}. Put them in the "permission" claim of the user's token.
internal static class CatalogPermissions
{
    public const string CreateProduct = "Catalog.CreateProduct";
    public const string ChangeProductPrice = "Catalog.ChangeProductPrice";
    public const string DiscontinueProduct = "Catalog.DiscontinueProduct";
    public const string GetProducts = "Catalog.GetProducts";
}
