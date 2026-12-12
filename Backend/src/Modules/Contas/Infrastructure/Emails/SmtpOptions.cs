namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

public sealed class SmtpOptions
{
    public string Servidor { get; set; } = string.Empty;

    public int Porta { get; set; }

    public SegurancaDoSmtp Seguranca { get; set; } = SegurancaDoSmtp.Tls;

    public string Usuario { get; set; } = string.Empty;

    public string Senha { get; set; } = string.Empty;

    public string Remetente { get; set; } = string.Empty;

    public int MaximoPorHora { get; set; } = 200;
}
