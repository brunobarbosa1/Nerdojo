using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ExcluirCartao;

internal sealed class ExcluirCartaoCommandValidator : AbstractValidator<ExcluirCartaoCommand>
{
    public ExcluirCartaoCommandValidator()
    {
        RuleFor(command => command.CartaoId).NotEmpty().WithMessage("Informe o cartão.");
    }
}
