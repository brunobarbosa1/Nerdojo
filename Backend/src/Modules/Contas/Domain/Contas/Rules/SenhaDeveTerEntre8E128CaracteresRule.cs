using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;

public sealed class SenhaDeveTerEntre8E128CaracteresRule : IBusinessRule
{
    public const int TamanhoMinimo = 8;
    public const int TamanhoMaximo = 128;

    private readonly string? _senha;

    internal SenhaDeveTerEntre8E128CaracteresRule(string? senha)
    {
        _senha = senha;
    }

    public string Message => $"A senha deve ter entre {TamanhoMinimo} e {TamanhoMaximo} caracteres.";

    public bool IsBroken() => _senha is null || _senha.Length is < TamanhoMinimo or > TamanhoMaximo;
}
