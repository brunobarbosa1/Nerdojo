using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.ExcluirTag;

public sealed record ExcluirTagCommand(Guid TagId) : CommandBase;
