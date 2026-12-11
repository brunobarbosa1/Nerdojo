using System.Reflection;
using System.Runtime.CompilerServices;
using NetArchTest.Rules;
using NUnit.Framework;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Architecture;

public static class ArchitectureAssertions
{
    private const BindingFlags AllInstanceMembers =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    public static void AssertNoFailingTypes(IEnumerable<Type> failingTypes, string rule)
    {
        var names = failingTypes.Select(type => type.FullName ?? type.Name).Distinct().ToList();

        Assert.That(names, Is.Empty, $"Rule violated: {rule}{Environment.NewLine}Offending types:{Environment.NewLine}  {string.Join(Environment.NewLine + "  ", names)}");
    }

    public static void AssertNoDependency(IEnumerable<Assembly> assemblies, IEnumerable<string> forbiddenNamespaces, string rule)
    {
        var forbidden = forbiddenNamespaces.ToArray();
        if (forbidden.Length == 0)
        {
            return;
        }

        var result = Types.InAssemblies(assemblies)
            .Should()
            .NotHaveDependencyOnAny(forbidden)
            .GetResult();

        var failing = result.FailingTypeNames?.ToList() ?? new List<string>();

        Assert.That(failing, Is.Empty, $"Rule violated: {rule}{Environment.NewLine}Offending types:{Environment.NewLine}  {string.Join(Environment.NewLine + "  ", failing)}");
    }

    public static IEnumerable<Type> GetTypes(Assembly assembly) =>
        assembly.GetTypes().Where(type => !IsCompilerGenerated(type));

    public static bool IsCompilerGenerated(Type type) =>
        type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)
        || type.Name.Contains('<', StringComparison.Ordinal);

    public static bool IsPublic(Type type) => type.IsPublic || type.IsNestedPublic;

    public static bool ImplementsOpenGeneric(Type type, Type openGenericInterface) =>
        type.GetInterfaces().Any(@interface =>
            @interface.IsGenericType && @interface.GetGenericTypeDefinition() == openGenericInterface);

    /// Immutable = every instance field is readonly and every property setter is absent or init-only,
    /// across the whole inheritance chain.
    public static bool IsImmutable(Type type)
    {
        for (var current = type; current is not null && current != typeof(object); current = current.BaseType)
        {
            if (current.GetFields(AllInstanceMembers).Any(field => !field.IsInitOnly))
            {
                return false;
            }

            if (current.GetProperties(AllInstanceMembers).Any(property => property.SetMethod is not null && !IsInitOnly(property.SetMethod)))
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsInitOnly(MethodInfo setter) =>
        setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit));
}
