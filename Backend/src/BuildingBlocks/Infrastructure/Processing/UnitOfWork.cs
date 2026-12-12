using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

internal sealed class UnitOfWork(DbContext context, IDomainEventsDispatcher domainEventsDispatcher) : IUnitOfWork
{
    public async Task<int> CommitAsync(CancellationToken cancellationToken)
    {
        await domainEventsDispatcher.DispatchEventsAsync(cancellationToken);

        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new UniqueConstraintViolationException(exception);
        }
    }
}
