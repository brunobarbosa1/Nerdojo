using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.AvisarTentativaDeCadastro;

internal sealed class AvisarTentativaDeCadastroCommandHandler(
    ILinksDoSite linksDoSite,
    IRemetenteDeEmails remetenteDeEmails) : ICommandHandler<AvisarTentativaDeCadastroCommand>
{
    public Task Handle(AvisarTentativaDeCadastroCommand command, CancellationToken cancellationToken) =>
        remetenteDeEmails.EnviarAsync(
            EmailsDaConta.TentativaDeCadastro(command.Email, linksDoSite.EsqueciASenha),
            cancellationToken);
}
