namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

public interface IRemetenteDeEmails
{
    Task EnviarAsync(EmailDaConta email, CancellationToken cancellationToken);
}
