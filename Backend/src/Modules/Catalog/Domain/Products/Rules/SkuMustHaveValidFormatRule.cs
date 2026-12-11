using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products.Rules;

public sealed class SkuMustHaveValidFormatRule : IBusinessRule
{
    private const int MinLength = 3;
    private const int MaxLength = 32;

    private readonly string? _value;

    internal SkuMustHaveValidFormatRule(string? value)
    {
        _value = value;
    }

    public string Message => $"SKU must have {MinLength}-{MaxLength} characters: letters, digits or '-'.";

    public bool IsBroken()
    {
        var value = _value?.Trim();

        return value is null
            || value.Length is < MinLength or > MaxLength
            || !value.All(character => char.IsAsciiLetterOrDigit(character) || character == '-');
    }
}
