using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;

internal sealed class CadastrarContaCommandHandler(
    IContaRepository contaRepository,
    IVerificadorDeEmailEmUso verificador,
    IServicoDeCredenciais servicoDeCredenciais) : ICommandHandler<CadastrarContaCommand, Guid>
{
    public async Task<Guid> Handle(CadastrarContaCommand command, CancellationToken cancellationToken)
    {
        var senha = Senha.Criar(command.Senha);
        var conta = Conta.Cadastrar(command.Nome, command.Email, verificador);

        await contaRepository.AdicionarAsync(conta, cancellationToken);
        await servicoDeCredenciais.CriarAsync(conta.Id, Conta.NormalizarEmail(command.Email), senha, cancellationToken);

        return conta.Id.Value;
    }
}
