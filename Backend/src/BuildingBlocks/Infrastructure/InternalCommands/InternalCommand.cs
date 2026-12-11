namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.InternalCommands;

/// Row of the module's internal_commands table. Mapped in EF only so the command pipeline can mark it
/// as processed in the same transaction as the changes the command made (ADR 0020).
internal sealed class InternalCommand
{
    private InternalCommand()
    {
        Type = string.Empty;
        Data = string.Empty;
    }

    public Guid Id { get; private set; }

    public DateTime EnqueueDate { get; private set; }

    public string Type { get; private set; }

    public string Data { get; private set; }

    public DateTime? ProcessedDate { get; private set; }

    public string? Error { get; private set; }

    public int Attempts { get; private set; }

    public void MarkAsProcessed(DateTime processedDate)
    {
        ProcessedDate = processedDate;
    }
}
