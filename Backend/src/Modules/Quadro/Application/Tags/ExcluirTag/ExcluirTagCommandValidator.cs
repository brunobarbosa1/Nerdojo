using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.ExcluirTag;

internal sealed class ExcluirTagCommandValidator : AbstractValidator<ExcluirTagCommand>
{
    public ExcluirTagCommandValidator()
    {
        RuleFor(command => command.TagId).NotEmpty().WithMessage("Informe a tag.");
    }
}
