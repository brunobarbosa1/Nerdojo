using System.Net.Http.Json;
using System.Text.Json.Nodes;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public sealed class CaixaDeEntrada : IAsyncDisposable
{
    private const int PortaDoSmtp = 1025;

    private const int PortaDaApi = 8025;

    private static readonly TimeSpan EsperaMaxima = TimeSpan.FromSeconds(20);

    private readonly IContainer _container;

    private CaixaDeEntrada(IContainer container)
    {
        _container = container;
        Api = new HttpClient { BaseAddress = new Uri($"http://{container.Hostname}:{container.GetMappedPublicPort(PortaDaApi)}") };
    }

    public string Servidor => _container.Hostname;

    public int Porta => _container.GetMappedPublicPort(PortaDoSmtp);

    private HttpClient Api { get; }

    public static async Task<CaixaDeEntrada> StartAsync()
    {
        var container = new ContainerBuilder("axllent/mailpit:v1.35.0")
            .WithEnvironment("MP_MAX_MESSAGES", "0")
            .WithEnvironment("MP_ENABLE_CHAOS", "true")
            .WithPortBinding(PortaDoSmtp, assignRandomHostPort: true)
            .WithPortBinding(PortaDaApi, assignRandomHostPort: true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request.ForPort(PortaDaApi).ForPath("/readyz")))
            .Build();
        await container.StartAsync();

        return new CaixaDeEntrada(container);
    }

    public async Task<EmailRecebido> EsperarAsync(string destinatario, string assunto)
    {
        var limite = DateTime.UtcNow.Add(EsperaMaxima);
        while (DateTime.UtcNow < limite)
        {
            if ((await RecebidosAsync(destinatario)).Find(email => email.Assunto == assunto) is { } recebido)
            {
                return recebido;
            }

            await Task.Delay(50);
        }

        throw new TimeoutException($"O e-mail \"{assunto}\" não chegou.");
    }

    public async Task<List<EmailRecebido>> RecebidosAsync(string destinatario)
    {
        var busca = await Api.GetFromJsonAsync<JsonNode>($"/api/v1/search?query={Uri.EscapeDataString($"to:\"{destinatario}\"")}");
        var emails = new List<EmailRecebido>();
        foreach (var resumo in busca!["messages"]!.AsArray())
        {
            var mensagem = await Api.GetFromJsonAsync<JsonNode>($"/api/v1/message/{resumo!["ID"]}");
            emails.Add(new EmailRecebido(mensagem!["Subject"]!.ToString(), mensagem["Text"]!.ToString()));
        }

        return emails;
    }

    public async Task<IAsyncDisposable> RecusarDestinatariosAsync(int codigo)
    {
        await DefinirRecusaAsync(codigo, probabilidade: 100);

        return new AoTerminar(() => DefinirRecusaAsync(codigo, probabilidade: 0));
    }

    public async Task<IAsyncDisposable> TravarAsync()
    {
        await _container.PauseAsync();

        return new AoTerminar(() => _container.UnpauseAsync());
    }

    public async ValueTask DisposeAsync()
    {
        Api.Dispose();
        await _container.DisposeAsync();
    }

    private async Task DefinirRecusaAsync(int codigo, int probabilidade)
    {
        var resposta = await Api.PutAsJsonAsync("/api/v1/chaos", new { Recipient = new { ErrorCode = codigo, Probability = probabilidade } });
        resposta.EnsureSuccessStatusCode();
    }

    private sealed class AoTerminar(Func<Task> acao) : IAsyncDisposable
    {
        public async ValueTask DisposeAsync() => await acao();
    }
}
