namespace Service.Kanban.Study.ArchTests;

internal static class SolutionLayout
{
    public static IReadOnlyList<string> GetModuleNames()
    {
        var modulesDirectory = Path.Combine(FindSolutionRoot(), "src", "Modules");

        return Directory.GetDirectories(modulesDirectory)
            .Select(Path.GetFileName)
            .OfType<string>()
            .Where(name => !name.StartsWith('.'))
            .Order(StringComparer.Ordinal)
            .ToList();
    }

    private static string FindSolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (directory.GetFiles("*.slnx").Length > 0)
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Solution root (folder with a .slnx file) not found.");
    }
}
