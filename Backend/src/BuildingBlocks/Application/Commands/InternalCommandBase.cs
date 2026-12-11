namespace Service.Kanban.Study.BuildingBlocks.Application.Commands;

/// Base for internal commands: commands the module schedules for itself (eventual consistency, ADR 0020).
/// They are persisted in the module's internal_commands table and processed in the background.
/// Concrete internal commands are internal sealed records:
/// <c>internal sealed record SendProductCreatedEmailCommand(Guid Id, Guid ProductId) : InternalCommandBase(Id);</c>.
public abstract record InternalCommandBase(Guid Id) : ICommand;
