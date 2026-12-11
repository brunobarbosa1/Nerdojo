namespace Service.Kanban.Study.BuildingBlocks.Application.Emails;

/// Port for sending e-mails. The host provides the adapter.
public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
