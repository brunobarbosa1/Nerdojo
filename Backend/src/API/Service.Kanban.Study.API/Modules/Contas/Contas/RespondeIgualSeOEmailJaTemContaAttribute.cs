using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Service.Kanban.Study.API.Modules.Contas.Contas;

[AttributeUsage(AttributeTargets.Method)]
public sealed class RespondeIgualSeOEmailJaTemContaAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is UniqueConstraintViolationException)
        {
            context.Result = new AcceptedResult(location: null, MensagemDto.CadastroRecebido);
        }
    }
}
