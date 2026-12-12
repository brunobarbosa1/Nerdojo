using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ReenviarConfirmacao;

internal sealed class ReenviarConfirmacaoCommandValidator : AbstractValidator<ReenviarConfirmacaoCommand>
{
    public ReenviarConfirmacaoCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Email).EmailValido();
    }
}
