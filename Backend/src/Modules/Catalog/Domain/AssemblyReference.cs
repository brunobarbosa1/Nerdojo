using System.Reflection;

namespace Service.Kanban.Study.Modules.Catalog.Domain;

public static class AssemblyReference
{
    public static Assembly Assembly { get; } = typeof(AssemblyReference).Assembly;
}
