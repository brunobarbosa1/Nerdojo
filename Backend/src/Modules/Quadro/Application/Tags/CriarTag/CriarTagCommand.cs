using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;

public sealed record CriarTagCommand(string Nome, string Cor) : CommandBase<Guid>;
