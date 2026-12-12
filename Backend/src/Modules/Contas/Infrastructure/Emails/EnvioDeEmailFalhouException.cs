namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed class EnvioDeEmailFalhouException(string tipoDoErro)
    : Exception($"O servidor de e-mail não aceitou o envio ({tipoDoErro}).");
