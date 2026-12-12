using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.EditarCartao;

public sealed record EditarCartaoCommand(Guid CartaoId, string Titulo, string? Descricao, IReadOnlyList<Guid> TagIds)
    : CommandBase;
