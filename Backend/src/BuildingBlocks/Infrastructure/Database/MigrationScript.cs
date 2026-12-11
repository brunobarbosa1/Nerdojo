namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;

/// A SQL script embedded in a module's Infrastructure assembly (Database/Migrations/*.sql).
public sealed record MigrationScript(string Module, string Name, string Sql)
{
    public string Key => $"{Module}/{Name}";
}
