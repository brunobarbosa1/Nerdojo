using System.Reflection;
using Service.Kanban.Study.BuildingBlocks.Testing.Architecture;
using static Service.Kanban.Study.BuildingBlocks.Testing.Architecture.ArchitectureAssertions;

namespace Service.Kanban.Study.ArchTests;

/// Rules between modules (ADR 0002, 0004, 0005, 0014). Modules are discovered from the src/Modules folders,
/// so a new module is checked automatically as soon as its folder exists.
[TestFixture]
public sealed class SolutionArchitectureTests
{
    private static readonly string RootNamespace =
        typeof(SolutionArchitectureTests).Assembly.GetName().Name!.Replace(".ArchTests", string.Empty, StringComparison.Ordinal);

    private static readonly Lazy<IReadOnlyList<ModuleAssemblies>> LazyModules = new(() =>
        SolutionLayout.GetModuleNames()
            .Select(moduleName => ModuleAssemblies.Load(RootNamespace, moduleName))
            .ToList());

    private static IReadOnlyList<ModuleAssemblies> Modules => LazyModules.Value;

    private static Assembly ApiAssembly => typeof(Program).Assembly;

    [Test]
    public void EveryModuleFolder_IsReferencedByThisTestProject()
    {
        // Loading throws with an explicit message when a module's projects are not referenced here.
        Assert.That(Modules, Is.Not.Empty, "No modules found under src/Modules.");
    }

    [Test]
    public void Modules_DoNotDependOn_OtherModulesInternals()
    {
        foreach (var module in Modules)
        {
            var otherModulesInternals = Modules
                .Where(other => other.Name != module.Name)
                .SelectMany(other => new[]
                {
                    $"{other.Namespace}.Domain",
                    $"{other.Namespace}.Application",
                    $"{other.Namespace}.Infrastructure",
                });

            AssertNoDependency(
                module.All,
                otherModulesInternals,
                $"Module {module.Name} may only reference other modules' IntegrationEvents (asynchronous integration).");
        }
    }

    [Test]
    public void BuildingBlocks_DoNotDependOn_Modules()
    {
        var buildingBlocks = new[] { "Domain", "Application", "Infrastructure" }
            .Select(layer => Assembly.Load(new AssemblyName($"{RootNamespace}.BuildingBlocks.{layer}")));

        AssertNoDependency(
            buildingBlocks,
            [$"{RootNamespace}.Modules"],
            "BuildingBlocks are generic: they never know about a specific module.");
    }

    [Test]
    public void ApiModuleEndpoints_DoNotDependOn_OtherModules()
    {
        foreach (var module in Modules)
        {
            var otherModules = Modules
                .Where(other => other.Name != module.Name)
                .Select(other => other.Namespace)
                .ToArray();

            if (otherModules.Length == 0)
            {
                continue;
            }

            var result = NetArchTest.Rules.Types.InAssembly(ApiAssembly)
                .That()
                .ResideInNamespace($"{RootNamespace}.API.Modules.{module.Name}")
                .Should()
                .NotHaveDependencyOnAny(otherModules)
                .GetResult();

            Assert.That(
                result.FailingTypeNames ?? Array.Empty<string>(),
                Is.Empty,
                $"API endpoints of {module.Name} only talk to the {module.Name} module.");
        }
    }

    [Test]
    public void ApiEndpoints_UseOnlyModuleFacades_NotDomainOrInfrastructure()
    {
        var forbidden = Modules.SelectMany(module => new[] { $"{module.Namespace}.Domain", $"{module.Namespace}.Infrastructure" });

        var result = NetArchTest.Rules.Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace($"{RootNamespace}.API.Modules")
            .Should()
            .NotHaveDependencyOnAny(forbidden.ToArray())
            .GetResult();

        Assert.That(
            result.FailingTypeNames ?? Array.Empty<string>(),
            Is.Empty,
            "Endpoints send commands/queries through the module facade (ADR 0006). Only Configuration/Modules may reference module Infrastructure.");
    }
}
