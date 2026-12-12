using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.EditarCartao;

internal sealed class EditarCartaoCommandValidator : AbstractValidator<EditarCartaoCommand>
{
    public EditarCartaoCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.CartaoId).NotEmpty().WithMessage("Informe o cartão.");
        RuleFor(command => command.Titulo).TituloDeCartao();
        RuleFor(command => command.Descricao).DescricaoDeCartao();
        RuleFor(command => command.TagIds).TagsDeCartao();
    }
}
