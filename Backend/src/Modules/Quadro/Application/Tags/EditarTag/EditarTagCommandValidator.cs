using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;
using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.EditarTag;

internal sealed class EditarTagCommandValidator : AbstractValidator<EditarTagCommand>
{
    public EditarTagCommandValidator()
    {
        RuleFor(command => command.TagId).NotEmpty().WithMessage("Informe a tag.");
        RuleFor(command => command.Nome)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O nome da tag deve ter entre 1 e 30 caracteres.")
            .MaximumLength(30).WithMessage("O nome da tag deve ter entre 1 e 30 caracteres.");
        RuleFor(command => command.Nome).WithoutControlCharacters().WithMessage("O nome da tag não pode ter quebras de linha nem caracteres de controle.");
        RuleFor(command => command.Cor)
            .Must(cor => cor is not null && Cor.Paleta.Contains(cor.Trim().ToLowerInvariant()))
            .WithMessage($"A cor deve ser uma destas: {string.Join(", ", Cor.Paleta)}.");
    }
}
