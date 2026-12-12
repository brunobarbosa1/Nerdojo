namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

public sealed record EmailDaConta(string Destinatario, string Assunto, string Texto)
{
    public bool UsaAReservaDeEnvios { get; init; }

    public override string ToString() => nameof(EmailDaConta);
}
