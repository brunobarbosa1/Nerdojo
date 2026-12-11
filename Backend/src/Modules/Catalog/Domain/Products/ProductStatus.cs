using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products;

public sealed record ProductStatus : ValueObject
{
    private ProductStatus(string value)
    {
        Value = value;
    }

    public string Value { get; }

    internal static ProductStatus Active => new("Active");

    internal static ProductStatus Discontinued => new("Discontinued");

    internal bool IsDiscontinued => this == Discontinued;
}
