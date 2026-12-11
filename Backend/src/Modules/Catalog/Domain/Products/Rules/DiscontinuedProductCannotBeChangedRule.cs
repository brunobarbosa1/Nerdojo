using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products.Rules;

public sealed class DiscontinuedProductCannotBeChangedRule : IBusinessRule
{
    private readonly ProductStatus _status;

    internal DiscontinuedProductCannotBeChangedRule(ProductStatus status)
    {
        _status = status;
    }

    public string Message => "A discontinued product cannot be changed.";

    public bool IsBroken() => _status.IsDiscontinued;
}
