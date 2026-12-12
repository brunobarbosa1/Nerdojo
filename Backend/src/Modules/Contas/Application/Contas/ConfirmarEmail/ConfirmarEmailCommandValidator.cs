using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ConfirmarEmail;

internal sealed class ConfirmarEmailCommandValidator : AbstractValidator<ConfirmarEmailCommand>
{
    public ConfirmarEmailCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Conta).ContaDoLink();

        RuleFor(command => command.Token).TokenDoLink();

        RuleFor(command => command.Senha).SenhaInformada();
    }
}
