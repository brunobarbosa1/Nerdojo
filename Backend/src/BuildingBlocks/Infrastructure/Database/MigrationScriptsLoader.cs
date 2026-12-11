using System.Reflection;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;

/// Loads the scripts embedded with LogicalName "migrations/{file}.sql" (see the module Infrastructure .csproj).
public static class MigrationScriptsLoader
{
    public const string ResourcePrefix = "migrations/";

    public static IReadOnlyList<MigrationScript> Load(Assembly assembly, string module)
    {
        var resourceNames = assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal);

        var scripts = new List<MigrationScript>();
        foreach (var resourceName in resourceNames)
        {
            using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Resource {resourceName} not found.");
            using var reader = new StreamReader(stream);
            scripts.Add(new MigrationScript(module, resourceName[ResourcePrefix.Length..], reader.ReadToEnd()));
        }

        return scripts;
    }
}
