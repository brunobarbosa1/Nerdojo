using System.Reflection;

namespace Service.Kanban.Study.Modules.Quadro.Application;

public static class AssemblyReference
{
    public static Assembly Assembly { get; } = typeof(AssemblyReference).Assembly;
}
