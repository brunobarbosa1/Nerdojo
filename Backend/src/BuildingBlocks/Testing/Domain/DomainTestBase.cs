using Service.Kanban.Study.BuildingBlocks.Domain;
using NUnit.Framework;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Domain;

/// Base for domain unit tests. A test has exactly two possible outcomes (README §3.10):
/// a domain event was published, or a business rule was broken.
public abstract class DomainTestBase
{
    [TearDown]
    public void ResetSystemClock()
    {
        SystemClock.Reset();
    }

    protected static TDomainEvent AssertPublishedDomainEvent<TDomainEvent>(Entity aggregate)
        where TDomainEvent : IDomainEvent
    {
        var domainEvents = DomainEventsTestHelper.GetAllDomainEvents(aggregate).OfType<TDomainEvent>().ToList();

        Assert.That(domainEvents, Has.Count.EqualTo(1), $"Expected exactly one {typeof(TDomainEvent).Name} to be published.");

        return domainEvents[0];
    }

    protected static IReadOnlyList<TDomainEvent> AssertPublishedDomainEvents<TDomainEvent>(Entity aggregate)
        where TDomainEvent : IDomainEvent
    {
        var domainEvents = DomainEventsTestHelper.GetAllDomainEvents(aggregate).OfType<TDomainEvent>().ToList();

        Assert.That(domainEvents, Is.Not.Empty, $"Expected {typeof(TDomainEvent).Name} to be published.");

        return domainEvents;
    }

    protected static void AssertDomainEventNotPublished<TDomainEvent>(Entity aggregate)
        where TDomainEvent : IDomainEvent
    {
        var domainEvents = DomainEventsTestHelper.GetAllDomainEvents(aggregate).OfType<TDomainEvent>();

        Assert.That(domainEvents, Is.Empty, $"{typeof(TDomainEvent).Name} should not be published.");
    }

    protected static void AssertBrokenRule<TRule>(TestDelegate act)
        where TRule : class, IBusinessRule
    {
        var exception = Assert.Throws<BusinessRuleValidationException>(act, $"Expected {typeof(TRule).Name} to be broken.");

        Assert.That(exception?.BrokenRule, Is.TypeOf<TRule>());
    }
}
