using Service.Kanban.Study.BuildingBlocks.Domain;
using NUnit.Framework;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

public static class BusinessRuleAssertions
{
    public static void AssertBrokenRuleAsync<TRule>(AsyncTestDelegate act)
        where TRule : class, IBusinessRule
    {
        var exception = Assert.ThrowsAsync<BusinessRuleValidationException>(act, $"Expected {typeof(TRule).Name} to be broken.");

        Assert.That(exception?.BrokenRule, Is.TypeOf<TRule>());
    }
}
