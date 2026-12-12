using FluentValidation;

namespace Service.Kanban.Study.BuildingBlocks.Application.Validation;

public static class ControlCharacterValidation
{
    public static IRuleBuilderOptions<T, string> WithoutControlCharacters<T>(this IRuleBuilder<T, string> ruleBuilder) =>
        ruleBuilder.Must(text => text is null || !text.Any(char.IsControl));
}
