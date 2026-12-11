using System.Reflection;
using System.Runtime.ExceptionServices;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

/// Calls Handle(request, cancellationToken) on a handler resolved through its closed generic interface.
/// Reflection is used instead of a mediator library (ADR 0019); exceptions keep their original stack trace.
internal static class HandlerInvoker
{
    private const string HandleMethodName = "Handle";

    public static async Task InvokeAsync(Type handlerInterface, object handler, object request, CancellationToken cancellationToken)
    {
        await (Task)Invoke(handlerInterface, handler, request, cancellationToken);
    }

    public static async Task<TResult> InvokeAsync<TResult>(Type handlerInterface, object handler, object request, CancellationToken cancellationToken)
    {
        return await (Task<TResult>)Invoke(handlerInterface, handler, request, cancellationToken);
    }

    private static object Invoke(Type handlerInterface, object handler, object request, CancellationToken cancellationToken)
    {
        var method = handlerInterface.GetMethod(HandleMethodName)
            ?? throw new InvalidOperationException($"{handlerInterface} does not declare a {HandleMethodName} method.");

        try
        {
            return method.Invoke(handler, [request, cancellationToken])
                ?? throw new InvalidOperationException($"{handler.GetType()}.{HandleMethodName} returned null.");
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }
}
