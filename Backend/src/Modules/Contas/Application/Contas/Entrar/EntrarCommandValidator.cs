using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;
using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Entrar;

internal sealed class EntrarCommandValidator : AbstractValidator<EntrarCommand>
{
    public EntrarCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("Informe o e-mail.")
            .MaximumLength(254).WithMessage("Informe um e-mail válido.")
            .WithoutControlCharacters().WithMessage("Informe um e-mail válido.");
        RuleFor(command => command.Senha)
            .NotEmpty().WithMessage("Informe a senha.")
            .MaximumLength(SenhaDeveTerEntre8E128CaracteresRule.TamanhoMaximo)
            .WithMessage($"A senha deve ter entre {SenhaDeveTerEntre8E128CaracteresRule.TamanhoMinimo} e {SenhaDeveTerEntre8E128CaracteresRule.TamanhoMaximo} caracteres.");
    }
}
