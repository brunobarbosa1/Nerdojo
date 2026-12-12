using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.EditarTag;

internal sealed class EditarTagCommandValidator : AbstractValidator<EditarTagCommand>
{
    public EditarTagCommandValidator()
    {
        RuleFor(command => command.TagId).NotEmpty().WithMessage("Informe a tag.");
        RuleFor(command => command.Nome).NotEmpty().MaximumLength(30).WithMessage("O nome da tag deve ter entre 1 e 30 caracteres.");
        RuleFor(command => command.Nome).WithoutControlCharacters().WithMessage("O nome da tag não pode ter quebras de linha nem caracteres de controle.");
        RuleFor(command => command.Cor).NotEmpty().MaximumLength(20).WithMessage("Informe uma cor da paleta.");
    }
}
