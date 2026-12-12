using System.Reflection;
using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.BuildingBlocks.Testing.Architecture;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using static Service.Kanban.Study.BuildingBlocks.Testing.Architecture.ArchitectureAssertions;

namespace Service.Kanban.Study.ArchTests;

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
        Assert.That(Modules, Is.Not.Empty, "No modules found under src/Modules.");
    }

    [Test]
    public void Modules_DoNotDependOn_OtherModules()
    {
        foreach (var module in Modules)
        {
            var otherModules = Modules
                .Where(other => other.Name != module.Name)
                .Select(other => other.Namespace);

            AssertNoDependency(
                module.All,
                otherModules,
                $"Module {module.Name} must not depend on any other module: modules share only the tenant id (ADR 0034).");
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

    [Test]
    public void ControllerActions_HavePermissionOrAllowAnonymous()
    {
        var actionsWithoutAccessRule = ControllerActions()
            .Where(action => !RequiresPermission(action) && !AllowsAnonymous(action))
            .Select(Describe)
            .ToList();

        Assert.That(
            actionsWithoutAccessRule,
            Is.Empty,
            "Every action needs [HasPermission(...)] or [AllowAnonymous] on the action or on its controller (ADR 0026).");
    }

    [Test]
    public void ControllerActions_DoNotCombineAllowAnonymousWithPermission()
    {
        var actionsWithBothRules = ControllerActions()
            .Where(action => RequiresPermission(action) && AllowsAnonymous(action))
            .Select(Describe)
            .ToList();

        Assert.That(
            actionsWithBothRules,
            Is.Empty,
            "[AllowAnonymous] silently wins over [HasPermission]. Keep only one of them for each action, counting the controller attributes.");
    }

    [Test]
    public void Controllers_RouteUnderApiV1()
    {
        var controllersOutsideV1 = ApiAssembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(ControllerBase)))
            .Where(controller => controller.GetCustomAttribute<RouteAttribute>()?.Template.StartsWith("api/v1/", StringComparison.Ordinal) != true)
            .Select(controller => controller.FullName)
            .ToList();

        Assert.That(
            controllersOutsideV1,
            Is.Empty,
            "Every controller needs [Route(\"api/v1/...\")]: business routes are versioned by URL.");
    }

    [Test]
    public void ControllerActions_DoNotEscapeTheControllerRoute()
    {
        var actionsWithAbsoluteRoute = ControllerActions()
            .Where(action => action.GetCustomAttributes()
                .OfType<IRouteTemplateProvider>()
                .Any(route => route.Template is { } template
                    && (template.StartsWith('/') || template.StartsWith('~'))))
            .Select(Describe)
            .ToList();

        Assert.That(
            actionsWithAbsoluteRoute,
            Is.Empty,
            "An action route starting with / or ~/ ignores the controller's api/v1 prefix.");
    }

    [Test]
    public void CommandsQueriesRequestsAndActions_DoNotReceiveTenantId()
    {
        var messageTypes = Modules
            .Select(module => module.Application)
            .Append(ApiAssembly)
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.Name.EndsWith("Command", StringComparison.Ordinal)
                || type.Name.EndsWith("Query", StringComparison.Ordinal)
                || type.Name.EndsWith("Request", StringComparison.Ordinal));

        var tenantIdInputs = messageTypes
            .SelectMany(type => type.GetProperties().Select(property => (Owner: type.Name, property.Name)))
            .Concat(ControllerActions().SelectMany(action => action.GetParameters().Select(parameter => (Owner: Describe(action), Name: parameter.Name!))))
            .Where(input => input.Name.Equals("TenantId", StringComparison.OrdinalIgnoreCase)
                || input.Name.Equals("ContaId", StringComparison.OrdinalIgnoreCase))
            .Select(input => $"{input.Owner}.{input.Name}")
            .ToList();

        Assert.That(
            tenantIdInputs,
            Is.Empty,
            "The tenant (the account id) comes only from the tenant_id claim. Commands, queries, requests and actions never receive it as TenantId or ContaId (ADR 0033).");
    }

    private static IEnumerable<MethodInfo> ControllerActions() =>
        ApiAssembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(ControllerBase)))
            .SelectMany(controller => controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(method => !method.IsSpecialName && !method.IsDefined(typeof(NonActionAttribute)));

    private static bool RequiresPermission(MethodInfo action) =>
        action.IsDefined(typeof(HasPermissionAttribute)) || action.DeclaringType!.IsDefined(typeof(HasPermissionAttribute));

    private static bool AllowsAnonymous(MethodInfo action) =>
        action.IsDefined(typeof(AllowAnonymousAttribute)) || action.DeclaringType!.IsDefined(typeof(AllowAnonymousAttribute));

    private static string Describe(MethodInfo action) => $"{action.DeclaringType!.Name}.{action.Name}";
}
