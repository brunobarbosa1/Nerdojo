using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

public sealed record Money : ValueObject
{
    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }

    public string Currency { get; }

    public static Money Of(decimal amount, string currency)
    {
        CheckRule(new MoneyAmountCannotBeNegativeRule(amount));
        CheckRule(new MoneyCurrencyMustBeIsoCodeRule(currency));

        return new Money(decimal.Round(amount, 2), currency.ToUpperInvariant());
    }
}
