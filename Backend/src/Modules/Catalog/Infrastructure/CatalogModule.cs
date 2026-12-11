using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Catalog.Application.Contracts;
using Service.Kanban.Study.Modules.Catalog.Infrastructure.Configuration;

namespace Service.Kanban.Study.Modules.Catalog.Infrastructure;

/// Facade implementation registered in the host. Every call gets its own scope in the module container.
public sealed class CatalogModule : ICatalogModule
{
    public Task ExecuteCommandAsync(ICommand command, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteCommandAsync(CatalogCompositionRoot.ServiceProvider, command, cancellationToken);

    public Task<TResult> ExecuteCommandAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteCommandAsync(CatalogCompositionRoot.ServiceProvider, command, cancellationToken);

    public Task<TResult> ExecuteQueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteQueryAsync(CatalogCompositionRoot.ServiceProvider, query, cancellationToken);
}
