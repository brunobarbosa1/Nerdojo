using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed partial class ProcessadorDeEmails(
    CanalDeEmails canal,
    IServiceProvider serviceProvider,
    ILogger<ProcessadorDeEmails> logger) : BackgroundService
{
    private const int EnviosAoMesmoTempo = 4;

    private static readonly TimeSpan[] EsperasEntreTentativas = [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30)];

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Parallel.ForEachAsync(
            canal.Pedidos.ReadAllAsync(stoppingToken),
            new ParallelOptions { MaxDegreeOfParallelism = EnviosAoMesmoTempo, CancellationToken = stoppingToken },
            async (pedido, cancellationToken) => await ProcessarAsync(pedido, cancellationToken));

    private async Task ProcessarAsync(ICommand pedido, CancellationToken cancellationToken)
    {
        foreach (var espera in EsperasEntreTentativas)
        {
            if (await TentarAsync(pedido, cancellationToken))
            {
                return;
            }

            await Task.Delay(espera, cancellationToken);
        }

        if (!await TentarAsync(pedido, cancellationToken))
        {
            LogDesistencia(logger, pedido.GetType().Name);
        }
    }

    private async Task<bool> TentarAsync(ICommand pedido, CancellationToken cancellationToken)
    {
        try
        {
            await ModuleRequestExecutor.ExecuteCommandAsync(serviceProvider, pedido, cancellationToken);
            return true;
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "{Command} was dropped after all attempts.")]
    private static partial void LogDesistencia(ILogger logger, string command);
}
