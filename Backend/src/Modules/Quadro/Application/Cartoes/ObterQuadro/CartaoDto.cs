namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed record CartaoDto(Guid Id, string Titulo, string? Descricao, IReadOnlyList<TagDoCartaoDto> Tags);
