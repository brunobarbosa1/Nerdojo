using System.Reflection;

namespace Service.Kanban.Study.Modules.Quadro.Domain;

public static class AssemblyReference
{
    public static Assembly Assembly { get; } = typeof(AssemblyReference).Assembly;
}
