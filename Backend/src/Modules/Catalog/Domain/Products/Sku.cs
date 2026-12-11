using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Catalog.Domain.Products.Rules;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products;

/// Stock keeping unit. Value object: sealed record, private constructor, static factory that checks its rule.
public sealed record Sku : ValueObject
{
    private Sku(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Sku Of(string value)
    {
        CheckRule(new SkuMustHaveValidFormatRule(value));

        return new Sku(value.Trim().ToUpperInvariant());
    }
}
