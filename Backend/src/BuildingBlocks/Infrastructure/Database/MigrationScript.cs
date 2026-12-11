namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;

public sealed record MigrationScript(string Module, string Name, string Sql)
{
    public string Key => $"{Module}/{Name}";
}
