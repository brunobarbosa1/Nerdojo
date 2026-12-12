using FluentValidation;

namespace Service.Kanban.Study.BuildingBlocks.Application.Validation;

public static class ControlCharacterValidation
{
    private const string LineBreaksAndTabs = "\n\r\t";

    public static IRuleBuilderOptions<T, string> WithoutControlCharacters<T>(this IRuleBuilder<T, string> ruleBuilder) =>
        ruleBuilder.Must(text => text is null || !text.Any(char.IsControl));

    public static IRuleBuilderOptions<T, string?> WithoutControlCharactersExceptLineBreaksAndTabs<T>(
        this IRuleBuilder<T, string?> ruleBuilder) =>
        ruleBuilder.Must(text => text is null || !text.Any(character => char.IsControl(character) && !LineBreaksAndTabs.Contains(character)));
}
