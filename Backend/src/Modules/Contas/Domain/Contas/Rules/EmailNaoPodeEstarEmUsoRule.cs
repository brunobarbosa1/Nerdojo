using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;

public sealed class EmailNaoPodeEstarEmUsoRule : IBusinessRule
{
    private readonly IVerificadorDeEmailEmUso _verificador;
    private readonly string _emailNormalizado;

    internal EmailNaoPodeEstarEmUsoRule(IVerificadorDeEmailEmUso verificador, string emailNormalizado)
    {
        _verificador = verificador;
        _emailNormalizado = emailNormalizado;
    }

    public string Message => "Já existe uma conta com este e-mail.";

    public bool IsBroken() => _verificador.EstaEmUso(_emailNormalizado);
}
