using Npgsql;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;

public static class DatabaseAvailability
{
    public static bool IsUnavailable(Exception? exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is NpgsqlException { IsTransient: true })
            {
                return true;
            }
        }

        return false;
    }
}
