using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Contas.Application.Contracts;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Configuration;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure;

public sealed class ContasModule : IContasModule
{
    public Task ExecuteCommandAsync(ICommand command, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteCommandAsync(ContasCompositionRoot.ServiceProvider, command, cancellationToken);

    public Task<TResult> ExecuteCommandAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteCommandAsync(ContasCompositionRoot.ServiceProvider, command, cancellationToken);

    public Task<TResult> ExecuteQueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default) =>
        ModuleRequestExecutor.ExecuteQueryAsync(ContasCompositionRoot.ServiceProvider, query, cancellationToken);
}
