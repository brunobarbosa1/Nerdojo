using FluentValidation;
using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags.Rules;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags;

internal static class CamposDeTagValidation
{
    private const int TamanhoMinimo = NomeDaTagDeveTerEntre1E30CaracteresRule.TamanhoMinimo;
    private const int TamanhoMaximo = NomeDaTagDeveTerEntre1E30CaracteresRule.TamanhoMaximo;

    public static void NomeDeTag<T>(this IRuleBuilderInitial<T, string> nome) =>
        nome
            .NotEmpty().WithMessage($"O nome da tag deve ter entre {TamanhoMinimo} e {TamanhoMaximo} caracteres.")
            .MaximumLength(TamanhoMaximo).WithMessage($"O nome da tag deve ter entre {TamanhoMinimo} e {TamanhoMaximo} caracteres.")
            .WithoutControlCharacters().WithMessage("O nome da tag não pode ter quebras de linha nem caracteres de controle.");

    public static void CorDaPaleta<T>(this IRuleBuilderInitial<T, string> cor) =>
        cor
            .Must(valor => valor is not null && Cor.Paleta.Contains(valor.Trim().ToLowerInvariant()))
            .WithMessage($"A cor deve ser uma destas: {string.Join(", ", Cor.Paleta)}.");
}
