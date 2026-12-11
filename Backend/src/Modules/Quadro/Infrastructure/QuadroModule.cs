using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Quadro.Application.Contracts;
using Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure;

public sealed class QuadroModule : IQuadroModule
{
    public Task ExecuteCommandAsync(ICommand command, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteCommandAsync(QuadroCompositionRoot.ServiceProvider, command, cancellationToken);

    public Task<TResult> ExecuteCommandAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteCommandAsync(QuadroCompositionRoot.ServiceProvider, command, cancellationToken);

    public Task<TResult> ExecuteQueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteQueryAsync(QuadroCompositionRoot.ServiceProvider, query, cancellationToken);
}
