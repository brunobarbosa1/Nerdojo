namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed class LimiteDeEnvios(ContasOptions options)
{
    private const int ParteReservada = 4;

    private static readonly TimeSpan Janela = TimeSpan.FromHours(1);

    private readonly Lock _acesso = new();

    private readonly List<Vaga> _vagasNaJanela = [];

    private readonly int _maximo = options.Smtp.MaximoPorHora;

    public Vaga? TentarReservar(bool usaAReserva)
    {
        var agora = Environment.TickCount64;
        var limite = usaAReserva ? _maximo : _maximo - (_maximo / ParteReservada);
        lock (_acesso)
        {
            _vagasNaJanela.RemoveAll(vaga => agora - vaga.ReservadaEm >= Janela.TotalMilliseconds);
            if (_vagasNaJanela.Count >= limite)
            {
                return null;
            }

            var vaga = new Vaga(agora);
            _vagasNaJanela.Add(vaga);
            return vaga;
        }
    }

    public void Devolver(Vaga vaga)
    {
        lock (_acesso)
        {
            _vagasNaJanela.Remove(vaga);
        }
    }

    internal sealed class Vaga(long reservadaEm)
    {
        public long ReservadaEm { get; } = reservadaEm;
    }
}
