using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.EsqueciASenha;

internal sealed class EsqueciASenhaCommandValidator : AbstractValidator<EsqueciASenhaCommand>
{
    public EsqueciASenhaCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Email).EmailValido();
    }
}
