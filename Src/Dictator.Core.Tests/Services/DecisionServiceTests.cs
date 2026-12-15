using System;
using System.ComponentModel;
using Dictator.Core.Models;
using Dictator.Core.Services;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class DecisionServiceTests
{
    private Mock<IGameState> _gameStateMock = null!;
    private Mock<IAccountService> _accountServiceMock = null!;
    private Mock<IGroupService> _groupServiceMock = null!;
    private DecisionService _decisionService = null!;
    private Decision[] _sampleDecisions = null!;

    [SetUp]
    public void SetUp()
    {
        _gameStateMock = new Mock<IGameState>();
        _accountServiceMock = new Mock<IAccountService>();
        _groupServiceMock = new Mock<IGroupService>();
        _decisionService = new DecisionService(_gameStateMock.Object, _accountServiceMock.Object, _groupServiceMock.Object);

        _sampleDecisions =
        [
            new Decision(DecisionType.PleaseAGroup, DecisionSubType.None, 0, 0, "QLLMMLMM", "NMMLML", "MAKE ARMY CHIEF \"VICE-PRESIDENT\""),
            new Decision(DecisionType.PleaseAGroup, DecisionSubType.None, -1, -4, "LQNMOMNM", "MMMLMM", "SET UP FREE CLINICS for WORKERS "),
            new Decision(DecisionType.PleaseAllGroups, DecisionSubType.None, 0, -8, "NPPMMMMM", "LMMLMM", "DECREASE GENERAL TAXATION LEVEL ")
        ];

        _gameStateMock.Setup(g => g.GetDecisions()).Returns(_sampleDecisions);
    }

    [Test]
    public void GetDecisionsByType_ReturnsMatchingDecisions()
    {
        Decision[] result = _decisionService.GetDecisionsByType(DecisionType.PleaseAGroup);

        Assert.That(result.Length, Is.EqualTo(2));
        Assert.That(result[0].Text, Is.EqualTo("MAKE ARMY CHIEF \"VICE-PRESIDENT\""));
        Assert.That(result[1].Text, Is.EqualTo("SET UP FREE CLINICS for WORKERS "));
    }

    [Test]
    public void GetDecisionByTypeAndIndex_WithValidOption_ReturnsExpectedDecision()
    {
        Decision result = _decisionService.GetDecisionByTypeAndIndex(DecisionType.PleaseAGroup, 2);

        Assert.That(result.Text, Is.EqualTo("SET UP FREE CLINICS for WORKERS "));
    }

    [Test]
    public void GetDecisionByTypeAndIndex_WhenOptionExceedsCount_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _decisionService.GetDecisionByTypeAndIndex(DecisionType.PleaseAGroup, 5));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GetDecisionByTypeAndIndex_WhenOptionBelowOne_ThrowsArgumentOutOfRangeException(int optionNumber)
    {
        // Options are numbered from 1, as shown on the menu.
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _decisionService.GetDecisionByTypeAndIndex(DecisionType.PleaseAGroup, optionNumber));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void DoesPresidentialOptionExistAndIsAvailable_WhenOptionBelowOne_ReturnsFalse(int optionNumber)
    {
        bool available = _decisionService.DoesPresidentialOptionExistAndIsAvailable(DecisionType.PleaseAGroup, optionNumber);

        Assert.That(available, Is.False);
    }

    [Test]
    public void DoesPresidentialOptionExistAndIsAvailable_WhenUnused_ReturnsTrue()
    {
        bool available = _decisionService.DoesPresidentialOptionExistAndIsAvailable(DecisionType.PleaseAGroup, 1);

        Assert.That(available, Is.True);
    }

    [Test]
    public void DoesPresidentialOptionExistAndIsAvailable_WhenAlreadyUsed_ReturnsFalse()
    {
        _sampleDecisions[0].HasBeenUsed = true;

        bool available = _decisionService.DoesPresidentialOptionExistAndIsAvailable(DecisionType.PleaseAGroup, 1);

        Assert.That(available, Is.False);
    }

    [Test]
    public void DoesPresidentialOptionExistAndIsAvailable_WhenOptionOutOfBounds_ReturnsFalse()
    {
        bool available = _decisionService.DoesPresidentialOptionExistAndIsAvailable(DecisionType.PleaseAGroup, 99);

        Assert.That(available, Is.False);
    }

    [Test]
    public void MarkDecisionAsUsed_SetsHasBeenUsedTrue()
    {
        _decisionService.MarkDecisionAsUsed("DECREASE GENERAL TAXATION LEVEL ");

        Assert.That(_sampleDecisions[2].HasBeenUsed, Is.True);
    }

    [Test]
    public void ApplyDecisionEffects_InvokesGroupAndAccountServices()
    {
        Decision decision = _sampleDecisions[1];

        _decisionService.ApplyDecisionEffects(decision);

        _groupServiceMock.Verify(g => g.ApplyPopularityChange(decision.GroupPopularityChanges), Times.Once);
        _groupServiceMock.Verify(g => g.ApplyStrengthChange(decision.GroupStrengthChanges), Times.Once);
        _accountServiceMock.Verify(a => a.ApplyTreasuryChanges(decision.Cost, decision.MonthlyCost), Times.Once);
    }
}
