namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed class LimiteDeEnvios(ContasOptions options)
{
    private const int ParteReservada = 4;

    private static readonly TimeSpan Janela = TimeSpan.FromHours(1);

    private readonly Lock _acesso = new();

    private readonly List<long> _enviosNaJanela = [];

    private readonly int _maximo = options.Smtp.MaximoPorHora;

    public bool TentarReservar(bool usaAReserva)
    {
        var agora = Environment.TickCount64;
        var limite = usaAReserva ? _maximo : _maximo - (_maximo / ParteReservada);
        lock (_acesso)
        {
            _enviosNaJanela.RemoveAll(envio => agora - envio >= Janela.TotalMilliseconds);
            if (_enviosNaJanela.Count >= limite)
            {
                return false;
            }

            _enviosNaJanela.Add(agora);
            return true;
        }
    }

    public void Devolver()
    {
        lock (_acesso)
        {
            if (_enviosNaJanela.Count > 0)
            {
                _enviosNaJanela.RemoveAt(_enviosNaJanela.Count - 1);
            }
        }
    }
}
