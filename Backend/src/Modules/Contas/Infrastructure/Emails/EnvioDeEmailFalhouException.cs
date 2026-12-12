namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed class EnvioDeEmailFalhouException(string tipoDoErro, bool definitivo)
    : Exception($"O e-mail não foi enviado ({tipoDoErro}).")
{
    public bool Definitivo { get; } = definitivo;
}
