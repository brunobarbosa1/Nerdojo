using System.Net;
using System.Net.Sockets;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public sealed class SmtpQuePerdeAResposta : IDisposable
{
    private readonly TcpListener _servidor = new(IPAddress.Loopback, 0);

    private int _mensagensAceitas;

    public SmtpQuePerdeAResposta()
    {
        _servidor.Start();
        _ = AtenderAsync();
    }

    public int Porta => ((IPEndPoint)_servidor.LocalEndpoint).Port;

    public int MensagensAceitas => Volatile.Read(ref _mensagensAceitas);

    public void Dispose() => _servidor.Dispose();

    private async Task AtenderAsync()
    {
        try
        {
            while (true)
            {
                _ = ConversarAsync(await _servidor.AcceptTcpClientAsync());
            }
        }
        catch (Exception exception) when (exception is SocketException or ObjectDisposedException)
        {
            return;
        }
    }

    private async Task ConversarAsync(TcpClient cliente)
    {
        using (cliente)
        {
            using var leitor = new StreamReader(cliente.GetStream());
            await using var escritor = new StreamWriter(cliente.GetStream()) { NewLine = "\r\n", AutoFlush = true };
            await escritor.WriteLineAsync("220 teste");
            while (await leitor.ReadLineAsync() is { } comando)
            {
                if (!comando.StartsWith("DATA", StringComparison.OrdinalIgnoreCase))
                {
                    await escritor.WriteLineAsync("250 ok");
                    continue;
                }

                await escritor.WriteLineAsync("354 pode mandar");
                while (await leitor.ReadLineAsync() is { } linha && linha != ".")
                {
                }

                Interlocked.Increment(ref _mensagensAceitas);
                return;
            }
        }
    }
}
