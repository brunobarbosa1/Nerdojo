using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

public sealed class MoneyCurrencyMustBeIsoCodeRule : IBusinessRule
{
    private readonly string? _currency;

    internal MoneyCurrencyMustBeIsoCodeRule(string? currency)
    {
        _currency = currency;
    }

    public string Message => "Currency must be a 3-letter ISO 4217 code.";

    public bool IsBroken() =>
        _currency is null || _currency.Length != 3 || !_currency.All(char.IsAsciiLetter);
}
