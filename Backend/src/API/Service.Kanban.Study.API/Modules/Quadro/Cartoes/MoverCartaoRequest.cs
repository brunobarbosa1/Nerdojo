namespace Service.Kanban.Study.API.Modules.Quadro.Cartoes;

public sealed record MoverCartaoRequest(string Coluna, Guid? AntesDeCartaoId, Guid? DepoisDeCartaoId);
