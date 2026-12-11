namespace Service.Kanban.Study.BuildingBlocks.Domain;

/// Base for value objects. Concrete value objects are sealed records with a private constructor
/// and a static factory (e.g. <c>Money.Of(...)</c>). Records give structural equality for free (ADR 0022).
public abstract record ValueObject
{
    protected static void CheckRule(IBusinessRule rule)
    {
        if (rule.IsBroken())
        {
            throw new BusinessRuleValidationException(rule);
        }
    }
}
