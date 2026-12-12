using System.Text;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public sealed class RegistroDeLogs
{
    private readonly StringWriter _escrita = new(new StringBuilder());

    public void Capturar() => Console.SetOut(TextWriter.Synchronized(_escrita));

    public string Ler()
    {
        Console.Out.Flush();

        return _escrita.ToString();
    }
}
