using Service.Kanban.Study.BuildingBlocks.Application.Queries;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.ObterTags;

public sealed record ObterTagsQuery : IQuery<IReadOnlyList<TagDto>>;
