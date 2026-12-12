using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags.Rules;

public sealed class NomeDaTagDeveSerUnicoNoQuadroRule : IBusinessRule
{
    private readonly IVerificadorDeNomeDeTag _verificador;
    private readonly string _nome;
    private readonly TagId? _excetoTag;

    internal NomeDaTagDeveSerUnicoNoQuadroRule(IVerificadorDeNomeDeTag verificador, string nome, TagId? excetoTag)
    {
        _verificador = verificador;
        _nome = nome;
        _excetoTag = excetoTag;
    }

    public string Message => $"Já existe uma tag chamada '{_nome}' neste quadro.";

    public bool IsBroken() => _verificador.EstaEmUso(_nome, _excetoTag);
}
