namespace Service.Kanban.Study.BuildingBlocks.Application.Exceptions;

/// Thrown when an aggregate addressed by a command does not exist. Mapped to HTTP 404.
public sealed class NotFoundException : Exception
{
    public NotFoundException(string aggregateName, object id)
        : base($"{aggregateName} with id '{id}' was not found.")
    {
        AggregateName = aggregateName;
        AggregateId = id.ToString() ?? string.Empty;
    }

    public string AggregateName { get; }

    public string AggregateId { get; }
}
