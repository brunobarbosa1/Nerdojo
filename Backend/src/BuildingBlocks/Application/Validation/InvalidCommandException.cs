namespace Service.Kanban.Study.BuildingBlocks.Application.Validation;

public sealed class InvalidCommandException : Exception
{
    public InvalidCommandException(IReadOnlyCollection<string> errors)
        : base("Invalid command: " + string.Join(" ", errors))
    {
        Errors = errors;
    }

    public IReadOnlyCollection<string> Errors { get; }
}
