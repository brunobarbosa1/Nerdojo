namespace Service.Kanban.Study.BuildingBlocks.Application.Exceptions;

public sealed class NotFoundException(string aggregateName, object id)
    : Exception($"{aggregateName} with id '{id}' was not found.");
