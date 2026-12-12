namespace Service.Kanban.Study.BuildingBlocks.Application.Exceptions;

public sealed class ConcurrentChangeException(Exception innerException)
    : Exception("The data was changed by another operation at the same time.", innerException);
