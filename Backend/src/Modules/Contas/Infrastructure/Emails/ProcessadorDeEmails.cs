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

    private const int MaximoEsperandoNovaTentativa = 1000;

    private static readonly TimeSpan[] EsperasEntreTentativas = [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30)];

    private int _esperandoNovaTentativa;

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Parallel.ForEachAsync(
            canal.Pedidos.ReadAllAsync(stoppingToken),
            new ParallelOptions { MaxDegreeOfParallelism = EnviosAoMesmoTempo, CancellationToken = stoppingToken },
            async (pedido, cancellationToken) => await ProcessarAsync(pedido, cancellationToken));

    private async Task ProcessarAsync(PedidoNaFila pedido, CancellationToken cancellationToken)
    {
        try
        {
            await ModuleRequestExecutor.ExecuteCommandAsync(serviceProvider, pedido.Pedido, cancellationToken);
        }
        catch (EnvioDeEmailFalhouException falha) when (falha.Definitivo)
        {
            LogDesistencia(logger, pedido.Nome, pedido.Tentativa);
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            Reagendar(pedido, cancellationToken);
        }
    }

    private void Reagendar(PedidoNaFila pedido, CancellationToken cancellationToken)
    {
        if (pedido.Tentativa > EsperasEntreTentativas.Length)
        {
            LogDesistencia(logger, pedido.Nome, pedido.Tentativa);
            return;
        }

        if (Interlocked.Increment(ref _esperandoNovaTentativa) > MaximoEsperandoNovaTentativa)
        {
            Interlocked.Decrement(ref _esperandoNovaTentativa);
            LogDesistencia(logger, pedido.Nome, pedido.Tentativa);
            return;
        }

        _ = VoltarParaAFilaAsync(pedido, cancellationToken);
    }

    private async Task VoltarParaAFilaAsync(PedidoNaFila pedido, CancellationToken cancellationToken)
    {
        await Task.Delay(EsperasEntreTentativas[pedido.Tentativa - 1], cancellationToken)
            .ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        Interlocked.Decrement(ref _esperandoNovaTentativa);
        if (!cancellationToken.IsCancellationRequested)
        {
            canal.Escrever(pedido with { Tentativa = pedido.Tentativa + 1 });
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "{Command} was dropped after {Attempts} attempt(s).")]
    private static partial void LogDesistencia(ILogger logger, string command, int attempts);
}
