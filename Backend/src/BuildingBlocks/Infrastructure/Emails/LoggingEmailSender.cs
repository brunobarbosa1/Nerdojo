using Service.Kanban.Study.BuildingBlocks.Application.Emails;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Emails;

/// Development adapter: writes e-mails to the log. Replace with a real adapter (SMTP, SendGrid...) in the host.
public sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("E-mail to {To}: {Subject}", message.To, message.Subject);
        return Task.CompletedTask;
    }
}
