namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public sealed class RegistroDeLogs
{
    private readonly StringWriter _escrita = new();
    private readonly TextWriter _escritaSincronizada;

    public RegistroDeLogs()
    {
        _escritaSincronizada = TextWriter.Synchronized(_escrita);
    }

    public void Capturar() => Console.SetOut(_escritaSincronizada);

    public string Ler()
    {
        lock (_escritaSincronizada)
        {
            return _escrita.ToString();
        }
    }
}
