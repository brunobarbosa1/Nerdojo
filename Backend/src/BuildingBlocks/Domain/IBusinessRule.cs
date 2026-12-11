namespace Service.Kanban.Study.BuildingBlocks.Domain;

public interface IBusinessRule
{
    string Message { get; }

    bool IsBroken();
}
