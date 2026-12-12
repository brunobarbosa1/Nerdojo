using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.TrocarSenha;

internal sealed class TrocarSenhaCommandValidator : AbstractValidator<TrocarSenhaCommand>
{
    public TrocarSenhaCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.SenhaAtual).SenhaInformada();

        RuleFor(command => command.NovaSenha)
            .SenhaNova()
            .NotEqual(command => command.SenhaAtual).WithMessage("A nova senha deve ser diferente da atual.");
    }
}
