using System.Threading.Channels;
using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed partial class CanalDeEmails(ILogger<CanalDeEmails> logger)
{
    private const int PedidosNaFila = 1000;

    private readonly Channel<ICommand> _canal = Channel.CreateBounded<ICommand>(PedidosNaFila);

    public ChannelReader<ICommand> Pedidos => _canal.Reader;

    public void Escrever(ICommand pedido)
    {
        if (!_canal.Writer.TryWrite(pedido))
        {
            LogFilaCheia(logger, pedido.GetType().Name);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "E-mail queue is full: {Command} was dropped.")]
    private static partial void LogFilaCheia(ILogger logger, string command);
}
