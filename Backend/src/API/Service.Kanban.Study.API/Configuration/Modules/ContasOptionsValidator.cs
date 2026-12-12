using System.Net;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Service.Kanban.Study.API.Configuration.Modules;

internal sealed class ContasOptionsValidator(IHostEnvironment environment) : IValidateOptions<ContasOptions>
{
    public const string UrlPublicaSetting = "App:UrlPublica";

    public const string CertificadoDasChavesSetting = "App:CertificadoDasChaves";

    public const string EmailSection = "Email";

    private const int SmallestHourlyMaximum = 4;

    public ValidateOptionsResult Validate(string? name, ContasOptions options)
    {
        var failures = Failures(options).ToList();

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private static bool IsPublicUrl(string url, bool allowsHttp) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttps || (allowsHttp && uri.Scheme == Uri.UriSchemeHttp))
        && uri.Query.Length == 0
        && uri.Fragment.Length == 0
        && uri.UserInfo.Length == 0;

    private static bool IsKeyCertificate(string certificate)
    {
        var isValid = CertificadoDasChaves.TentarLer(certificate, out var parsed);
        parsed?.Dispose();

        return isValid;
    }

    private static bool IsThisMachine(string host) =>
        host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
        || (IPAddress.TryParse(host, out var address) && IPAddress.IsLoopback(address));

    private IEnumerable<string> Failures(ContasOptions options)
    {
        var smtp = options.Smtp;
        if (!IsPublicUrl(options.UrlPublica, allowsHttp: environment.IsDevelopment()))
        {
            yield return $"{UrlPublicaSetting} needs the absolute address of the site, with https outside Development and without query or fragment.";
        }

        if (!IsKeyCertificate(options.CertificadoDasChaves)
            && !(environment.IsDevelopment() && options.CertificadoDasChaves.Length == 0))
        {
            yield return $"{CertificadoDasChavesSetting} needs a certificate and its RSA private key with {CertificadoDasChaves.MenorChave} bits or more, as PEM in Base64. It is optional only in Development.";
        }

        if (string.IsNullOrWhiteSpace(smtp.Servidor) || smtp.Porta is < 1 or > 65535)
        {
            yield return $"{EmailSection} needs Servidor and Porta.";
        }

        if (!MailboxAddress.TryParse(smtp.Remetente, out _))
        {
            yield return $"{EmailSection}:Remetente needs an e-mail address.";
        }

        if (!Enum.IsDefined(smtp.Seguranca)
            || (smtp.Seguranca == SegurancaDoSmtp.Nenhuma && !environment.IsDevelopment() && !IsThisMachine(smtp.Servidor)))
        {
            yield return $"{EmailSection}:Seguranca needs Tls or StartTls outside Development, unless the server is this machine.";
        }

        if (smtp.MaximoPorHora < SmallestHourlyMaximum)
        {
            yield return $"{EmailSection}:MaximoPorHora needs {SmallestHourlyMaximum} or more.";
        }

        if (smtp.Usuario.Length > 0 != smtp.Senha.Length > 0)
        {
            yield return $"{EmailSection} needs Usuario and Senha together.";
        }
    }
}
