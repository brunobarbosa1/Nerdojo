namespace Service.Kanban.Study.API.Modules.Contas.Contas;

public sealed record CadastrarContaRequest(string Nome, string Email, string Senha)
{
    public override string ToString() => nameof(CadastrarContaRequest);
}
