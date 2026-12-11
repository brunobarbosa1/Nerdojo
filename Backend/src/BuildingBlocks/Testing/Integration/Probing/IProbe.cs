namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration.Probing;

/// Observable effect of an asynchronous process (GOOS "sampling", README §3.14).
public interface IProbe
{
    bool IsSatisfied();

    Task SampleAsync();

    string DescribeFailure();
}
