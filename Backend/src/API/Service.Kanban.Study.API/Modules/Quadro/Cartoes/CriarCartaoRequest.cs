namespace Service.Kanban.Study.API.Modules.Quadro.Cartoes;

public sealed record CriarCartaoRequest(string Titulo, string? Descricao, IReadOnlyList<Guid>? TagIds, string? Coluna);
