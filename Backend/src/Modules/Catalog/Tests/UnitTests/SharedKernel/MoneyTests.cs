using Service.Kanban.Study.BuildingBlocks.Testing.Domain;
using Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

namespace Service.Kanban.Study.Modules.Catalog.UnitTests.SharedKernel;

[TestFixture]
public sealed class MoneyTests : DomainTestBase
{
    [Test]
    public void Of_WithNegativeAmount_BreaksMoneyAmountCannotBeNegativeRule()
    {
        AssertBrokenRule<MoneyAmountCannotBeNegativeRule>(() => Money.Of(-1m, "BRL"));
    }

    [Test]
    public void Of_WithInvalidCurrency_BreaksMoneyCurrencyMustBeIsoCodeRule()
    {
        AssertBrokenRule<MoneyCurrencyMustBeIsoCodeRule>(() => Money.Of(10m, "REAL"));
    }

    [Test]
    public void Of_WithSameAmountAndCurrency_IsEqual()
    {
        Assert.That(Money.Of(10m, "brl"), Is.EqualTo(Money.Of(10.00m, "BRL")));
    }
}
