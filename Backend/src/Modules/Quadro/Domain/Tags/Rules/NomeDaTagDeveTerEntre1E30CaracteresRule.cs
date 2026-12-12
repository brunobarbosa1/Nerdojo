using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags.Rules;

public sealed class NomeDaTagDeveTerEntre1E30CaracteresRule : IBusinessRule
{
    public const int TamanhoMinimo = 1;
    public const int TamanhoMaximo = 30;

    private readonly string _nome;

    internal NomeDaTagDeveTerEntre1E30CaracteresRule(string nome)
    {
        _nome = nome;
    }

    public string Message => $"O nome da tag deve ter entre {TamanhoMinimo} e {TamanhoMaximo} caracteres.";

    public bool IsBroken() => _nome.Length is < TamanhoMinimo or > TamanhoMaximo;
}
