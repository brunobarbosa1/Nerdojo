using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.EnviarConfirmacaoDeEmail;

internal sealed class EnviarConfirmacaoDeEmailCommandHandler(
    IServicoDeCredenciais servicoDeCredenciais,
    ILinksDoSite linksDoSite,
    IRemetenteDeEmails remetenteDeEmails) : ICommandHandler<EnviarConfirmacaoDeEmailCommand>
{
    public async Task Handle(EnviarConfirmacaoDeEmailCommand command, CancellationToken cancellationToken)
    {
        var token = await servicoDeCredenciais.GerarTokenDeConfirmacaoAsync(command.Email, cancellationToken);
        if (token is null)
        {
            return;
        }

        await remetenteDeEmails.EnviarAsync(
            EmailsDaConta.Confirmacao(token.Email, linksDoSite.ConfirmarEmail(token)),
            cancellationToken);
    }
}
