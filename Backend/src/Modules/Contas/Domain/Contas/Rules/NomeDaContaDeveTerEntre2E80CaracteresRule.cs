using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;

public sealed class NomeDaContaDeveTerEntre2E80CaracteresRule : IBusinessRule
{
    public const int TamanhoMinimo = 2;
    public const int TamanhoMaximo = 80;

    private readonly string _nome;

    internal NomeDaContaDeveTerEntre2E80CaracteresRule(string nome)
    {
        _nome = nome;
    }

    public string Message => $"O nome deve ter entre {TamanhoMinimo} e {TamanhoMaximo} caracteres.";

    public bool IsBroken() => _nome.Length is < TamanhoMinimo or > TamanhoMaximo;
}
