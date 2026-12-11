using System.Reflection;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Architecture;

/// The four assemblies of a module, loaded by naming convention:
/// {Root}.Modules.{Module}.Domain | .Application | .Infrastructure | .IntegrationEvents.
public sealed record ModuleAssemblies(
    string Name,
    string Namespace,
    Assembly Domain,
    Assembly Application,
    Assembly Infrastructure,
    Assembly IntegrationEvents)
{
    public IReadOnlyList<Assembly> All => [Domain, Application, Infrastructure, IntegrationEvents];

    public static ModuleAssemblies Load(string rootNamespace, string moduleName)
    {
        var moduleNamespace = $"{rootNamespace}.Modules.{moduleName}";

        return new ModuleAssemblies(
            moduleName,
            moduleNamespace,
            LoadAssembly($"{moduleNamespace}.Domain"),
            LoadAssembly($"{moduleNamespace}.Application"),
            LoadAssembly($"{moduleNamespace}.Infrastructure"),
            LoadAssembly($"{moduleNamespace}.IntegrationEvents"));
    }

    /// For a module test project named "{Root}.Modules.{Module}.ArchTests".
    public static ModuleAssemblies FromModuleTestAssembly(Assembly testAssembly)
    {
        var testAssemblyName = testAssembly.GetName().Name
            ?? throw new InvalidOperationException("Test assembly has no name.");

        const string modulesSegment = ".Modules.";
        var modulesIndex = testAssemblyName.IndexOf(modulesSegment, StringComparison.Ordinal);
        if (modulesIndex < 0)
        {
            throw new InvalidOperationException(
                $"Test assembly '{testAssemblyName}' does not follow '{{Root}}.Modules.{{Module}}.ArchTests'.");
        }

        var rootNamespace = testAssemblyName[..modulesIndex];
        var moduleName = testAssemblyName[(modulesIndex + modulesSegment.Length)..].Split('.')[0];

        return Load(rootNamespace, moduleName);
    }

    private static Assembly LoadAssembly(string name)
    {
        try
        {
            return Assembly.Load(new AssemblyName(name));
        }
        catch (FileNotFoundException exception)
        {
            throw new InvalidOperationException(
                $"Assembly '{name}' not found. Add a ProjectReference to the module's Infrastructure and IntegrationEvents projects in this test project.",
                exception);
        }
    }
}
