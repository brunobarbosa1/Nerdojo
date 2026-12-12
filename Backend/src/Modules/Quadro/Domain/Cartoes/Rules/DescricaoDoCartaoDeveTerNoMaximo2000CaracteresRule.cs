using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class DescricaoDoCartaoDeveTerNoMaximo2000CaracteresRule : IBusinessRule
{
    public const int TamanhoMaximo = 2000;

    private readonly string? _descricao;

    internal DescricaoDoCartaoDeveTerNoMaximo2000CaracteresRule(string? descricao)
    {
        _descricao = descricao;
    }

    public string Message => $"A descrição do cartão deve ter no máximo {TamanhoMaximo} caracteres.";

    public bool IsBroken() => _descricao?.Length > TamanhoMaximo;
}
