using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.MoverCartao;

public sealed record MoverCartaoCommand(Guid CartaoId, string Coluna, Guid? AntesDeCartaoId, Guid? DepoisDeCartaoId)
    : CommandBase;
