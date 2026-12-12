using FluentValidation;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.CriarCartao;

internal sealed class CriarCartaoCommandValidator : AbstractValidator<CriarCartaoCommand>
{
    public CriarCartaoCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Titulo).TituloDeCartao();
        RuleFor(command => command.Descricao).DescricaoDeCartao();
        RuleFor(command => command.TagIds).TagsDeCartao();
        RuleFor(command => command.Coluna).ColunaDoQuadro();
    }
}
