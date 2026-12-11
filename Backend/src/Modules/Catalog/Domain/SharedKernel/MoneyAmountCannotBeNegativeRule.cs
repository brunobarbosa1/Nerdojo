using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

public sealed class MoneyAmountCannotBeNegativeRule : IBusinessRule
{
    private readonly decimal _amount;

    internal MoneyAmountCannotBeNegativeRule(decimal amount)
    {
        _amount = amount;
    }

    public string Message => "Money amount cannot be negative.";

    public bool IsBroken() => _amount < 0;
}
