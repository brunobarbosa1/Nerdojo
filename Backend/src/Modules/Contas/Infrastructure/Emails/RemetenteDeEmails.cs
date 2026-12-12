using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed class RemetenteDeEmails(ContasOptions options, LimiteDeEnvios limiteDeEnvios) : IRemetenteDeEmails
{
    private static readonly TimeSpan TempoMaximoDoEnvio = TimeSpan.FromSeconds(30);

    private readonly SmtpOptions _smtp = options.Smtp;

    public async Task EnviarAsync(EmailDaConta email, CancellationToken cancellationToken)
    {
        if (!limiteDeEnvios.TentarReservar(email.UsaAReservaDeEnvios))
        {
            throw new EnvioDeEmailFalhouException(nameof(LimiteDeEnvios), definitivo: true);
        }

        using var tempoMaximo = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        tempoMaximo.CancelAfter(TempoMaximoDoEnvio);

        try
        {
            using var mensagem = Mensagem(email);
            await EnviarAsync(mensagem, tempoMaximo.Token);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            var definitivo = NuncaVaiDarCerto(exception);
            if (!definitivo)
            {
                limiteDeEnvios.Devolver();
            }

            throw new EnvioDeEmailFalhouException(TipoDoErro(exception), definitivo);
        }
    }

    private static string TipoDoErro(Exception exception) =>
        exception is SmtpCommandException recusa
            ? $"{nameof(SmtpCommandException)} {(int)recusa.StatusCode}"
            : exception.GetType().Name;

    private static bool NuncaVaiDarCerto(Exception exception) =>
        exception is ParseException or NotSupportedException or SmtpCommandException { StatusCode: >= (SmtpStatusCode)500 };

    private static SecureSocketOptions Criptografia(SegurancaDoSmtp seguranca) =>
        seguranca switch
        {
            SegurancaDoSmtp.Tls => SecureSocketOptions.SslOnConnect,
            SegurancaDoSmtp.StartTls => SecureSocketOptions.StartTls,
            _ => SecureSocketOptions.None,
        };

    private MimeMessage Mensagem(EmailDaConta email)
    {
        var mensagem = new MimeMessage();
        mensagem.From.Add(MailboxAddress.Parse(_smtp.Remetente));
        mensagem.To.Add(new MailboxAddress(string.Empty, email.Destinatario));
        mensagem.Subject = email.Assunto;
        mensagem.Body = new TextPart("plain") { Text = email.Texto };

        return mensagem;
    }

    private async Task EnviarAsync(MimeMessage mensagem, CancellationToken cancellationToken)
    {
        using var cliente = new SmtpClient();
        await cliente.ConnectAsync(_smtp.Servidor, _smtp.Porta, Criptografia(_smtp.Seguranca), cancellationToken);
        if (_smtp.Usuario.Length > 0)
        {
            await cliente.AuthenticateAsync(_smtp.Usuario, _smtp.Senha, cancellationToken);
        }

        await cliente.SendAsync(new SendRequest(mensagem), cancellationToken);
        await cliente.DisconnectAsync(quit: true, cancellationToken);
    }
}
