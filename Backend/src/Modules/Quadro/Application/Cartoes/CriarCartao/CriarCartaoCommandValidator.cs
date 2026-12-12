using FluentValidation;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.CriarCartao;

internal sealed class CriarCartaoCommandValidator : AbstractValidator<CriarCartaoCommand>
{
    public CriarCartaoCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Titulo).TituloDeCartao();
        RuleFor(command => command.Descricao).DescricaoDeCartao();
        RuleFor(command => command.TagIds).TagsDeCartao();
        RuleFor(command => command.Coluna)
            .Must(coluna => coluna is null || Enum.GetNames<Coluna>().Contains(coluna, StringComparer.Ordinal))
            .WithMessage($"A coluna deve ser uma destas: {string.Join(", ", Enum.GetNames<Coluna>())}.");
    }
}
