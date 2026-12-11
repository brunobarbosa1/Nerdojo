using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Events;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;

namespace Service.Kanban.Study.Modules.Contas.Domain.Contas;

public sealed class Conta : Entity, IAggregateRoot
{
    private string _nome;
    private string _email;
    private DateTime _criadaEm;

    private Conta()
    {
    }

    private Conta(string nome, string email)
    {
        Id = new ContaId(Guid.NewGuid());
        _nome = nome;
        _email = email;
        _criadaEm = SystemClock.Now;
        AddDomainEvent(new ContaCadastradaDomainEvent(Id));
    }

    public ContaId Id { get; private set; }

    public static Conta Cadastrar(string nome, string email, IVerificadorDeEmailEmUso verificador)
    {
        var nomeSemEspacos = nome?.Trim() ?? string.Empty;
        var emailNormalizado = NormalizarEmail(email);

        CheckRule(new NomeDaContaDeveTerEntre2E80CaracteresRule(nomeSemEspacos));
        CheckRule(new EmailNaoPodeEstarEmUsoRule(verificador, emailNormalizado));

        return new Conta(nomeSemEspacos, emailNormalizado);
    }

    public static string NormalizarEmail(string email) => email?.Trim().ToLowerInvariant() ?? string.Empty;
}
