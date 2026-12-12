using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;
using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;

internal sealed class CadastrarContaCommandValidator : AbstractValidator<CadastrarContaCommand>
{
    private static readonly string NomeForaDoTamanho =
        $"O nome deve ter entre {NomeDaContaDeveTerEntre2E80CaracteresRule.TamanhoMinimo} e {NomeDaContaDeveTerEntre2E80CaracteresRule.TamanhoMaximo} caracteres.";

    public CadastrarContaCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Nome)
            .NotEmpty().WithMessage(NomeForaDoTamanho)
            .MinimumLength(NomeDaContaDeveTerEntre2E80CaracteresRule.TamanhoMinimo).WithMessage(NomeForaDoTamanho)
            .MaximumLength(NomeDaContaDeveTerEntre2E80CaracteresRule.TamanhoMaximo).WithMessage(NomeForaDoTamanho)
            .WithoutControlCharacters().WithMessage("O nome não pode ter quebras de linha nem caracteres de controle.");
        RuleFor(command => command.Email).EmailValido();

        RuleFor(command => command.Senha).SenhaNova();
    }
}
