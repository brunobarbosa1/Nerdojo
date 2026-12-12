namespace Service.Kanban.Study.Modules.Contas.Application.Contas;

public sealed record TokenDaContaDto(Guid ContaId, string Email, string Token)
{
    public override string ToString() => nameof(TokenDaContaDto);
}
