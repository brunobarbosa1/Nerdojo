using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;

internal sealed class CriarTagCommandValidator : AbstractValidator<CriarTagCommand>
{
    public CriarTagCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Nome).NomeDeTag();
        RuleFor(command => command.Cor).CorDaPaleta();
    }
}
