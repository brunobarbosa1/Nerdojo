namespace Service.Kanban.Study.BuildingBlocks.Domain;

/// A single business invariant. Implementations are sealed classes named "...Rule"
/// with an internal constructor that receives everything the rule needs.
public interface IBusinessRule
{
    string Message { get; }

    bool IsBroken();
}
