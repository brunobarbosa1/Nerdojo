using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products.Rules;

public sealed class ProductNameCannotBeEmptyRule : IBusinessRule
{
    private readonly string? _name;

    internal ProductNameCannotBeEmptyRule(string? name)
    {
        _name = name;
    }

    public string Message => "Product name cannot be empty.";

    public bool IsBroken() => string.IsNullOrWhiteSpace(_name);
}
