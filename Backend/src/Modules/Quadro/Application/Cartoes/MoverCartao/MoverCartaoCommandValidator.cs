using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.MoverCartao;

internal sealed class MoverCartaoCommandValidator : AbstractValidator<MoverCartaoCommand>
{
    public MoverCartaoCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.CartaoId).NotEmpty().WithMessage("Informe o cartão.");
        RuleFor(command => command.Coluna)
            .NotEmpty().WithMessage("Informe a coluna de destino.")
            .ColunaDoQuadro();
        RuleFor(command => command.AntesDeCartaoId)
            .NotEqual(Guid.Empty).WithMessage("Cada cartão vizinho precisa de um id válido.")
            .NotEqual(command => command.CartaoId).WithMessage("O cartão não pode ser vizinho dele mesmo.");
        RuleFor(command => command.DepoisDeCartaoId)
            .NotEqual(Guid.Empty).WithMessage("Cada cartão vizinho precisa de um id válido.")
            .NotEqual(command => command.CartaoId).WithMessage("O cartão não pode ser vizinho dele mesmo.")
            .Must((command, depoisDe) => depoisDe is null || depoisDe != command.AntesDeCartaoId)
            .WithMessage("Os dois vizinhos precisam ser cartões diferentes.");
    }
}
