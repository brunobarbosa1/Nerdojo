using System.Reflection;

namespace Service.Kanban.Study.Modules.Contas.Domain;

public static class AssemblyReference
{
    public static Assembly Assembly { get; } = typeof(AssemblyReference).Assembly;
}
