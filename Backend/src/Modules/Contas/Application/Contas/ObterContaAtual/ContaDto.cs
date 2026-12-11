namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ObterContaAtual;

public sealed class ContaDto
{
    public Guid Id { get; init; }

    public required string Nome { get; init; }

    public required string Email { get; init; }
}
