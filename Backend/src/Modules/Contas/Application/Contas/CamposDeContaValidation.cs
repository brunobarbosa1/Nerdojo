using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;
using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas;

internal static class CamposDeContaValidation
{
    private const string EmailInvalido = "Informe um e-mail válido.";

    private static readonly string SenhaForaDoTamanho =
        $"A senha deve ter entre {SenhaDeveTerEntre8E128CaracteresRule.TamanhoMinimo} e {SenhaDeveTerEntre8E128CaracteresRule.TamanhoMaximo} caracteres.";

    public static IRuleBuilderOptions<T, string> EmailValido<T>(this IRuleBuilder<T, string> campo) =>
        campo
            .NotEmpty().WithMessage(EmailInvalido)
            .MaximumLength(254).WithMessage(EmailInvalido)
            .WithoutControlCharacters().WithMessage(EmailInvalido)
            .EmailAddress().WithMessage(EmailInvalido);

    public static IRuleBuilderOptions<T, string> SenhaInformada<T>(this IRuleBuilder<T, string> campo) =>
        campo
            .NotEmpty().WithMessage("Informe a senha.")
            .MaximumLength(SenhaDeveTerEntre8E128CaracteresRule.TamanhoMaximo).WithMessage(SenhaForaDoTamanho);

    public static IRuleBuilderOptions<T, string> SenhaNova<T>(this IRuleBuilder<T, string> campo) =>
        campo
            .SenhaInformada()
            .MinimumLength(SenhaDeveTerEntre8E128CaracteresRule.TamanhoMinimo).WithMessage(SenhaForaDoTamanho);
}
