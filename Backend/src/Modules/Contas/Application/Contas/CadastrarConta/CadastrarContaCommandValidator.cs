using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;
using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;

internal sealed class CadastrarContaCommandValidator : AbstractValidator<CadastrarContaCommand>
{
    private static readonly string NomeForaDoTamanho =
        $"O nome deve ter entre {NomeDaContaDeveTerEntre2E80CaracteresRule.TamanhoMinimo} e {NomeDaContaDeveTerEntre2E80CaracteresRule.TamanhoMaximo} caracteres.";

    private static readonly string SenhaForaDoTamanho =
        $"A senha deve ter entre {SenhaDeveTerEntre8E128CaracteresRule.TamanhoMinimo} e {SenhaDeveTerEntre8E128CaracteresRule.TamanhoMaximo} caracteres.";

    public CadastrarContaCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Nome)
            .NotEmpty().WithMessage(NomeForaDoTamanho)
            .MinimumLength(NomeDaContaDeveTerEntre2E80CaracteresRule.TamanhoMinimo).WithMessage(NomeForaDoTamanho)
            .MaximumLength(NomeDaContaDeveTerEntre2E80CaracteresRule.TamanhoMaximo).WithMessage(NomeForaDoTamanho)
            .WithoutControlCharacters().WithMessage("O nome não pode ter quebras de linha nem caracteres de controle.");
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("Informe um e-mail válido.")
            .MaximumLength(254).WithMessage("Informe um e-mail válido.")
            .WithoutControlCharacters().WithMessage("Informe um e-mail válido.")
            .EmailAddress().WithMessage("Informe um e-mail válido.");
        RuleFor(command => command.Senha)
            .NotEmpty().WithMessage("Informe a senha.")
            .MinimumLength(SenhaDeveTerEntre8E128CaracteresRule.TamanhoMinimo).WithMessage(SenhaForaDoTamanho)
            .MaximumLength(SenhaDeveTerEntre8E128CaracteresRule.TamanhoMaximo).WithMessage(SenhaForaDoTamanho);
    }
}
