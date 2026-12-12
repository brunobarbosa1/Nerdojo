using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ExcluirCartao;

public sealed record ExcluirCartaoCommand(Guid CartaoId) : CommandBase;
