namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed class EnvioDeEmailFalhouException(string tipoDoErro, bool definitivo)
    : Exception($"O servidor de e-mail não aceitou o envio ({tipoDoErro}).")
{
    public bool Definitivo { get; } = definitivo;
}
