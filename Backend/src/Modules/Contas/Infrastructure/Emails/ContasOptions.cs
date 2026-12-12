namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

public sealed class ContasOptions
{
    public string UrlPublica { get; set; } = string.Empty;

    public string CertificadoDasChaves { get; set; } = string.Empty;

    public SmtpOptions Smtp { get; set; } = new();
}
