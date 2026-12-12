using FluentValidation;
using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes;

internal static class CamposDeCartaoValidation
{
    private const int TamanhoMaximoDoTitulo = TituloDoCartaoDeveTerEntre1E100CaracteresRule.TamanhoMaximo;
    private const int TamanhoMaximoDaDescricao = DescricaoDoCartaoDeveTerNoMaximo2000CaracteresRule.TamanhoMaximo;
    private const int MaximoDeTags = CartaoPodeTerNoMaximo10TagsRule.Maximo;

    public static void TituloDeCartao<T>(this IRuleBuilderInitial<T, string> titulo) =>
        titulo
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage($"O título do cartão deve ter entre 1 e {TamanhoMaximoDoTitulo} caracteres.")
            .MaximumLength(TamanhoMaximoDoTitulo).WithMessage($"O título do cartão deve ter entre 1 e {TamanhoMaximoDoTitulo} caracteres.")
            .WithoutControlCharacters().WithMessage("O título do cartão não pode ter quebras de linha nem caracteres de controle.");

    public static void DescricaoDeCartao<T>(this IRuleBuilderInitial<T, string?> descricao) =>
        descricao
            .Cascade(CascadeMode.Stop)
            .MaximumLength(TamanhoMaximoDaDescricao).WithMessage($"A descrição do cartão deve ter no máximo {TamanhoMaximoDaDescricao} caracteres.")
            .WithoutControlCharactersExceptLineBreaksAndTabs().WithMessage("A descrição do cartão não pode ter caracteres de controle além de quebras de linha e tabulações.");

    public static void TagsDeCartao<T>(this IRuleBuilderInitial<T, IReadOnlyList<Guid>> tagIds) =>
        tagIds
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Informe as tags do cartão, ou uma lista vazia.")
            .Must(ids => ids.Count <= MaximoDeTags).WithMessage($"O cartão pode ter no máximo {MaximoDeTags} tags.")
            .Must(ids => !ids.Contains(Guid.Empty)).WithMessage("Cada tag do cartão precisa de um id válido.")
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("O cartão não pode ter a mesma tag mais de uma vez.");
}
