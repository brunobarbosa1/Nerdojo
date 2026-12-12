using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;

internal sealed class CriarTagCommandValidator : AbstractValidator<CriarTagCommand>
{
    public CriarTagCommandValidator()
    {
        RuleFor(command => command.Nome).NotEmpty().MaximumLength(30).WithMessage("O nome da tag deve ter entre 1 e 30 caracteres.");
        RuleFor(command => command.Cor).NotEmpty().MaximumLength(20).WithMessage("Informe uma cor da paleta.");
    }
}
