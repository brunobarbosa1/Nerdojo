using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.EditarTag;

internal sealed class EditarTagCommandValidator : AbstractValidator<EditarTagCommand>
{
    public EditarTagCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.TagId).NotEmpty().WithMessage("Informe a tag.");
        RuleFor(command => command.Nome).NomeDeTag();
        RuleFor(command => command.Cor).CorDaPaleta();
    }
}
