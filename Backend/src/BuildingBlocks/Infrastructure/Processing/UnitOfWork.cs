using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

internal sealed class UnitOfWork(
    DbContext context,
    IDomainEventsDispatcher domainEventsDispatcher,
    ModuleDescriptor module) : IUnitOfWork, IAsyncDisposable
{
    private IDbContextTransaction? _tenantTransaction;

    public async Task BeginAsync(CancellationToken cancellationToken)
    {
        if (!module.IsTenantScoped)
        {
            return;
        }

        var tenantLockKey = $"{module.Schema}:{TenantScope.Current}";

        _tenantTransaction = await context.Database.BeginTransactionAsync(cancellationToken);
        await context.Database.ExecuteSqlAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({tenantLockKey}, 0))",
            cancellationToken);
    }

    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        await domainEventsDispatcher.DispatchEventsAsync(cancellationToken);

        try
        {
            await context.SaveChangesAsync(cancellationToken);

            if (_tenantTransaction is not null)
            {
                await _tenantTransaction.CommitAsync(cancellationToken);
            }
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrentChangeException(exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new UniqueConstraintViolationException(exception);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_tenantTransaction is not null)
        {
            await _tenantTransaction.DisposeAsync();
        }
    }
}
