using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class TituloDoCartaoDeveTerEntre1E100CaracteresRule : IBusinessRule
{
    public const int TamanhoMinimo = 1;
    public const int TamanhoMaximo = 100;

    private readonly string _titulo;

    internal TituloDoCartaoDeveTerEntre1E100CaracteresRule(string titulo)
    {
        _titulo = titulo;
    }

    public string Message => $"O título do cartão deve ter entre {TamanhoMinimo} e {TamanhoMaximo} caracteres.";

    public bool IsBroken() => _titulo.Length is < TamanhoMinimo or > TamanhoMaximo;
}
