using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;

namespace Service.Kanban.Study.Modules.Contas.Domain.Contas;

public sealed record Senha : ValueObject
{
    private Senha(string valor)
    {
        Valor = valor;
    }

    public string Valor { get; }

    public static Senha Criar(string valor)
    {
        CheckRule(new SenhaDeveTerEntre8E128CaracteresRule(valor));
        return new Senha(valor);
    }

    public override string ToString() => nameof(Senha);
}
