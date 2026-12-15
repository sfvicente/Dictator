using Dictator.Core.Configuration;
using Dictator.Core.Models;
using Dictator.Core.Services;

namespace Dictator.Core.Tests;

[TestFixture]
public class EngineTests
{
    private Mock<IGameState> _gameStateMock = null!;
    private Mock<IStateManagementService> _stateManagementServiceMock = null!;
    private Mock<IAccountService> _accountServiceMock = null!;
    private Mock<IStatsService> _statsServiceMock = null!;
    private Mock<IGovernmentService> _governmentServiceMock = null!;
    private Mock<IGroupService> _groupServiceMock = null!;
    private Mock<IReportService> _reportServiceMock = null!;
    private Mock<IPlotService> _plotServiceMock = null!;
    private Mock<IDecisionService> _decisionServiceMock = null!;
    private Mock<IAudienceService> _audienceServiceMock = null!;
    private Mock<INewsService> _newsServiceMock = null!;
    private Mock<IRevolutionService> _revolutionServiceMock = null!;
    private Mock<IScoreService> _scoreServiceMock = null!;
    private Mock<IEscapeService> _escapeServiceMock = null!;
    private Mock<IAssassinationService> _assassinationServiceMock = null!;
    private Mock<ILoanService> _loanServiceMock = null!;
    private Mock<IWarService> _warServiceMock = null!;
    private Engine _engine = null!;

    [SetUp]
    public void SetUp()
    {
        _gameStateMock = new Mock<IGameState>();
        _stateManagementServiceMock = new Mock<IStateManagementService>();
        _accountServiceMock = new Mock<IAccountService>();
        _statsServiceMock = new Mock<IStatsService>();
        _governmentServiceMock = new Mock<IGovernmentService>();
        _groupServiceMock = new Mock<IGroupService>();
        _reportServiceMock = new Mock<IReportService>();
        _plotServiceMock = new Mock<IPlotService>();
        _decisionServiceMock = new Mock<IDecisionService>();
        _audienceServiceMock = new Mock<IAudienceService>();
        _newsServiceMock = new Mock<INewsService>();
        _revolutionServiceMock = new Mock<IRevolutionService>();
        _scoreServiceMock = new Mock<IScoreService>();
        _escapeServiceMock = new Mock<IEscapeService>();
        _assassinationServiceMock = new Mock<IAssassinationService>();
        _loanServiceMock = new Mock<ILoanService>();
        _warServiceMock = new Mock<IWarService>();

        _engine = new Engine(
            _gameStateMock.Object,
            _stateManagementServiceMock.Object,
            _accountServiceMock.Object,
            _statsServiceMock.Object,
            _governmentServiceMock.Object,
            _groupServiceMock.Object,
            _reportServiceMock.Object,
            _plotServiceMock.Object,
            _decisionServiceMock.Object,
            _audienceServiceMock.Object,
            _newsServiceMock.Object,
            _revolutionServiceMock.Object,
            _scoreServiceMock.Object,
            _escapeServiceMock.Object,
            _assassinationServiceMock.Object,
            _loanServiceMock.Object,
            _warServiceMock.Object);
    }

    [Test]
    public void Initialise_ResetsTheGameStateForANewGame()
    {
        _engine.Initialise();

        _gameStateMock.Verify(g => g.Initialise(), Times.Once);
    }

    [Test]
    public void ShouldNewsHappen_WhenNewsServiceTriggersAndUnusedNewsExists_ReturnsTrue()
    {
        _newsServiceMock.Setup(n => n.ShouldNewsHappen()).Returns(true);
        _newsServiceMock.Setup(n => n.DoesUnusedNewsExist()).Returns(true);

        bool result = _engine.ShouldNewsHappen();

        Assert.That(result, Is.True);
    }

    [Test]
    public void ShouldNewsHappen_WhenNewsServiceDoesNotTrigger_ReturnsFalse()
    {
        _newsServiceMock.Setup(n => n.ShouldNewsHappen()).Returns(false);

        bool result = _engine.ShouldNewsHappen();

        Assert.That(result, Is.False);
        _newsServiceMock.Verify(n => n.DoesUnusedNewsExist(), Times.Never);
    }

    [Test]
    public void GetDecisionsByType_DelegatesToDecisionService()
    {
        _engine.GetDecisionsByType(DecisionType.ImproveYourChances);

        _decisionServiceMock.Verify(
            d => d.GetDecisionsByType(DecisionType.ImproveYourChances),
            Times.Once);
    }

    [Test]
    public void SelectRandomUnusedAudienceRequest_DelegatesToAudienceService()
    {
        _engine.SelectRandomUnusedAudienceRequest();

        _audienceServiceMock.Verify(
            a => a.SelectRandomUnusedAudienceRequest(),
            Times.Once);
    }

    [Test]
    public void AccountAndTreasuryMethods_DelegateToGameStateAndAccountService()
    {
        var expectedAccount = new Account { TreasuryBalance = 750 };
        var expectedTransfer = new SwissBankAccountTransfer { AmountStolen = 375, TreasuryPreviousBalance = 750 };
        var action = new Audience(GroupType.Army, -5, 0, "MMMMMMMM", "MMMMMM", "Test");

        _gameStateMock.Setup(g => g.GetAccount()).Returns(expectedAccount);
        _accountServiceMock.Setup(a => a.IsGovernmentBankrupt()).Returns(false);
        _accountServiceMock.Setup(a => a.TransferToSwissBankAccount()).Returns(expectedTransfer);
        _accountServiceMock.Setup(a => a.CanAfford(action)).Returns(true);

        Assert.That(_engine.GetAccount(), Is.SameAs(expectedAccount));
        Assert.That(_engine.IsGovernmentBankrupt(), Is.False);
        Assert.That(_engine.TransferToSwissBankAccount(), Is.SameAs(expectedTransfer));
        Assert.That(_engine.CanAfford(action), Is.True);

        _engine.PayMonthlyCosts();
        _engine.PayFromTreasury(10);
        _engine.ApplyBankruptcyEffects();

        _accountServiceMock.Verify(a => a.PayMonthlyCosts(), Times.Once);
        _accountServiceMock.Verify(a => a.PayFromTreasury(10), Times.Once);
        _accountServiceMock.Verify(a => a.ApplyBankruptcyEffects(), Times.Once);
    }

    [Test]
    public void WarAndAssassinationMethods_DelegateToWarAndAssassinationServices()
    {
        var warStats = new WarStats { RitimbanStrength = 15, LeftotanStrength = 10 };
        _assassinationServiceMock.Setup(a => a.ShouldAssassinationAttemptHappen()).Returns((true, GroupType.Peasants));
        _assassinationServiceMock.Setup(a => a.GetAssassinationGroupName(GroupType.Peasants)).Returns("The PEASANTS");
        _assassinationServiceMock.Setup(a => a.IsAssassinationSuccessful()).Returns(false);
        _warServiceMock.Setup(w => w.DoesConflictExist()).Returns(true);
        _warServiceMock.Setup(w => w.ShouldWarHappen()).Returns(true);
        _warServiceMock.Setup(w => w.BeginInvasion()).Returns(warStats);
        _warServiceMock.Setup(w => w.ExecuteWar(warStats)).Returns(true);

        var (shouldHappen, group) = _engine.ShouldAssassinationAttemptHappen();
        Assert.That(shouldHappen, Is.True);
        Assert.That(group, Is.EqualTo(GroupType.Peasants));
        Assert.That(_engine.GetAssassinationGroupName(GroupType.Peasants), Is.EqualTo("The PEASANTS"));
        Assert.That(_engine.IsAssassinationSuccessful(), Is.False);

        Assert.That(_engine.DoesConflictExist(), Is.True);
        Assert.That(_engine.ShouldWarHappen(), Is.True);
        Assert.That(_engine.BeginInvasion(), Is.SameAs(warStats));
        Assert.That(_engine.ExecuteWar(warStats), Is.True);

        _engine.ApplyThreatOfWarEffects();
        _warServiceMock.Verify(w => w.ApplyThreatOfWarEffects(), Times.Once);
    }

    [Test]
    public void RevolutionEscapeAndScoreMethods_DelegateToUnderlyingServices()
    {
        var revolutionary = new Revolutionary { RevolutionaryGroupName = "The ARMY", CombinedStrength = 12 };
        var revState = new RevolutionState { PlayerStrength = 4, RevolutionaryStrength = 12 };
        var score = new Score { TotalScore = 95 };

        _revolutionServiceMock.Setup(r => r.TryTriggerRevoltGroup()).Returns(true);
        _revolutionServiceMock.Setup(r => r.GetRevolutionary()).Returns(revolutionary);
        _revolutionServiceMock.Setup(r => r.GetRevolutionState()).Returns(revState);
        _revolutionServiceMock.Setup(r => r.DoesRevolutionSucceed()).Returns(false);
        _escapeServiceMock.Setup(e => e.IsPlayerAbleToEscapeByHelicopter()).Returns(true);
        _escapeServiceMock.Setup(e => e.IsPlayerAbleToEscapeAfterLosingWar()).Returns(true);
        _escapeServiceMock.Setup(e => e.DoesGuerrillaCatchPlayerEscaping()).Returns(false);
        _scoreServiceMock.Setup(s => s.GetCurrentHighScore()).Returns(100);
        _scoreServiceMock.Setup(s => s.GetCurrentScore()).Returns(score);

        Assert.That(_engine.TryTriggerRevoltGroup(), Is.True);
        Assert.That(_engine.GetRevolutionary(), Is.SameAs(revolutionary));
        Assert.That(_engine.GetRevolutionState(), Is.SameAs(revState));
        Assert.That(_engine.DoesRevolutionSucceed(), Is.False);
        Assert.That(_engine.IsPlayerAbleToEscapeByHelicopter(), Is.True);
        Assert.That(_engine.IsPlayerAbleToEscapeAfterLosingWar(), Is.True);
        Assert.That(_engine.DoesGuerrillaCatchPlayerEscaping(), Is.False);
        Assert.That(_engine.GetHighScore(), Is.EqualTo(100));
        Assert.That(_engine.GetCurrentScore(), Is.SameAs(score));

        _engine.PunishRevolutionaries();
        _engine.ApplyRevolutionCrushedEffects();
        _engine.PurchaseHelicopter();
        _engine.KillPlayer();
        _engine.SaveHighScore();

        _revolutionServiceMock.Verify(r => r.PunishRevolutionaries(), Times.Once);
        _revolutionServiceMock.Verify(r => r.ApplyRevolutionCrushedEffects(), Times.Once);
        _governmentServiceMock.Verify(g => g.PurchaseHelicopter(), Times.Once);
        _governmentServiceMock.Verify(g => g.KillPlayer(), Times.Once);
        _scoreServiceMock.Verify(s => s.SaveHighScore(), Times.Once);
    }
}
