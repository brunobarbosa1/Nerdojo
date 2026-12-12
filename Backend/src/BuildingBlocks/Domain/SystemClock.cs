namespace Service.Kanban.Study.BuildingBlocks.Domain;

public static class SystemClock
{
    public static DateTime Now => DateTime.UtcNow;
}
