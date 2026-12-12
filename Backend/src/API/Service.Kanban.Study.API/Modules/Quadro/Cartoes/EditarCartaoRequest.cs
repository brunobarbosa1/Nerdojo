namespace Service.Kanban.Study.API.Modules.Quadro.Cartoes;

public sealed record EditarCartaoRequest(string Titulo, string? Descricao, IReadOnlyList<Guid>? TagIds);
