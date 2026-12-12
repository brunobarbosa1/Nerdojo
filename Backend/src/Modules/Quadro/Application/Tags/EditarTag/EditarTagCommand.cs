using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.EditarTag;

public sealed record EditarTagCommand(Guid TagId, string Nome, string Cor) : CommandBase;
