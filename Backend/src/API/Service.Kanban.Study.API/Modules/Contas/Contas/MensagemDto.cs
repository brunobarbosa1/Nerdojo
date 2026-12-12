namespace Service.Kanban.Study.API.Modules.Contas.Contas;

public sealed record MensagemDto(string Mensagem)
{
    public static readonly MensagemDto CadastroRecebido = new("Enviamos um link para o seu e-mail.");
}
