using System.Threading.Channels;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed partial class CanalDeEmails(ILogger<CanalDeEmails> logger)
{
    private const int PedidosNaFila = 1000;

    private readonly Channel<PedidoNaFila> _canal = Channel.CreateBounded<PedidoNaFila>(PedidosNaFila);

    public ChannelReader<PedidoNaFila> Pedidos => _canal.Reader;

    public void Escrever(PedidoNaFila pedido)
    {
        if (!_canal.Writer.TryWrite(pedido))
        {
            LogFilaCheia(logger, pedido.Nome);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "E-mail queue is full: {Command} was dropped.")]
    private static partial void LogFilaCheia(ILogger logger, string command);
}
