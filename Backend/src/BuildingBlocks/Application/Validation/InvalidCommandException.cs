namespace Service.Kanban.Study.BuildingBlocks.Application.Validation;

public sealed class InvalidCommandException : Exception
{
    public InvalidCommandException(IReadOnlyDictionary<string, string[]> errorsByProperty)
        : base("Invalid command: " + string.Join(" ", errorsByProperty.Values.SelectMany(messages => messages)))
    {
        ErrorsByProperty = errorsByProperty;
    }

    public IReadOnlyDictionary<string, string[]> ErrorsByProperty { get; }
}
