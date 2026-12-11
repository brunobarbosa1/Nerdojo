using System.Reflection;

namespace Service.Kanban.Study.Modules.Contas.Application;

public static class AssemblyReference
{
    public static Assembly Assembly { get; } = typeof(AssemblyReference).Assembly;
}
