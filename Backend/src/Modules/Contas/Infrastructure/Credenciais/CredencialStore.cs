using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;

internal sealed class CredencialStore : UserOnlyStore<Credencial, ContasContext, Guid>
{
    public CredencialStore(ContasContext context, IdentityErrorDescriber describer)
        : base(context, describer)
    {
        AutoSaveChanges = false;
    }
}
