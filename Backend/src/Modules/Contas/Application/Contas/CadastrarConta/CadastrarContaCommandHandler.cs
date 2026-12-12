using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Contas.Application.Contas.AvisarTentativaDeCadastro;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;
using Service.Kanban.Study.Modules.Contas.Application.Contas.EnviarConfirmacaoDeEmail;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;

internal sealed class CadastrarContaCommandHandler(
    IContaRepository contaRepository,
    IVerificadorDeEmailEmUso verificador,
    IServicoDeCredenciais servicoDeCredenciais,
    IFilaDeEmails filaDeEmails) : ICommandHandler<CadastrarContaCommand>
{
    public async Task Handle(CadastrarContaCommand command, CancellationToken cancellationToken)
    {
        var email = Conta.NormalizarEmail(command.Email);
        var senha = Senha.Criar(command.Senha);

        try
        {
            var conta = Conta.Cadastrar(command.Nome, email, verificador);
            await contaRepository.AdicionarAsync(conta, cancellationToken);
            await servicoDeCredenciais.CriarAsync(conta.Id, email, senha, cancellationToken);
            filaDeEmails.Enfileirar(new EnviarConfirmacaoDeEmailCommand(email));
        }
        catch (BusinessRuleValidationException exception) when (exception.BrokenRule is EmailNaoPodeEstarEmUsoRule)
        {
            servicoDeCredenciais.CalcularHashDescartavel(senha);
            filaDeEmails.Enfileirar(new AvisarTentativaDeCadastroCommand(email));
        }
    }
}
