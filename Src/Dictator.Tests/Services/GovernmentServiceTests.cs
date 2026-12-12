using System;
using Dictator.Core.Services;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class GovernmentServiceTests
{
    private Mock<IRandomService> _randomServiceMock = null!;
    private IGovernment _government = null!;
    private GovernmentService _governmentService = null!;

    [SetUp]
    public void SetUp()
    {
        _randomServiceMock = new Mock<IRandomService>();
        // As in the game, the government comes from the game state, which sets its starting values.
        _government = new GameState().GetGovernment();
        _governmentService = new GovernmentService(_randomServiceMock.Object, _government);
    }

    [Test]
    public void AdvanceMonth_IncrementsMonthByOne()
    {
        _governmentService.AdvanceMonth();
        _governmentService.AdvanceMonth();

        Assert.AreEqual(2, _governmentService.GetMonth());
    }

    [Test]
    public void PurchaseHelicopter_SetsHasHelicopterTrue()
    {
        _governmentService.PurchaseHelicopter();

        Assert.IsTrue(_governmentService.HasPlayerPurchasedHelicopter());
    }

    [Test]
    public void KillPlayer_SetsIsPlayerAliveFalse()
    {
        _governmentService.KillPlayer();

        Assert.IsFalse(_governmentService.IsPlayerAlive());
    }

    [Test]
    public void SetMonthlyRevolutionStrength_UsesRandomRange10To12()
    {
        _randomServiceMock.Setup(r => r.Next(10, 13)).Returns(12);

        _governmentService.SetMonthlyRevolutionStrength();

        Assert.AreEqual(12, _governmentService.GetMonthlyRevolutionStrength());
    }

    [Test]
    public void SetPlotBonus_WithNegativeValue_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _governmentService.SetPlotBonus(-1));
    }
}
