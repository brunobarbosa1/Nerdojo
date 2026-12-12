using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.RedefinirSenha;

internal sealed class RedefinirSenhaCommandValidator : AbstractValidator<RedefinirSenhaCommand>
{
    public RedefinirSenhaCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Conta).ContaDoLink();

        RuleFor(command => command.Token).TokenDoLink();

        RuleFor(command => command.NovaSenha).SenhaNova();
    }
}
