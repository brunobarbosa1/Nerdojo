namespace Service.Kanban.Study.BuildingBlocks.Application.Validation;

/// Thrown by the command pipeline when a command fails FluentValidation. Mapped to HTTP 400.
public sealed class InvalidCommandException : Exception
{
    public InvalidCommandException(IReadOnlyCollection<string> errors)
        : base("Invalid command: " + string.Join(" ", errors))
    {
        Errors = errors;
    }

    public IReadOnlyCollection<string> Errors { get; }
}
