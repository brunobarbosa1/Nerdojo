using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.EnviarRedefinicaoDeSenha;

internal sealed class EnviarRedefinicaoDeSenhaCommandHandler(
    IServicoDeCredenciais servicoDeCredenciais,
    ILinksDoSite linksDoSite,
    IRemetenteDeEmails remetenteDeEmails) : ICommandHandler<EnviarRedefinicaoDeSenhaCommand>
{
    public async Task Handle(EnviarRedefinicaoDeSenhaCommand command, CancellationToken cancellationToken)
    {
        var token = await servicoDeCredenciais.GerarTokenDeRedefinicaoAsync(command.Email, cancellationToken);
        if (token is null)
        {
            return;
        }

        await remetenteDeEmails.EnviarAsync(
            EmailsDaConta.Redefinicao(token.Email, linksDoSite.RedefinirSenha(token)) with { UsaAReservaDeEnvios = token.EmailConfirmado },
            cancellationToken);
    }
}
