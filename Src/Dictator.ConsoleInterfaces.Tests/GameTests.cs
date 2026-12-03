using Dictator.ConsoleInterface;
using Dictator.ConsoleInterface.Common;
using Dictator.Core;
using Dictator.Core.Models;

namespace Dictator.ConsoleInterfaces.Tests;

[TestFixture]
public class GameTests
{
    private Mock<IEngine> _engineMock = null!;
    private Mock<IUserInterface> _uiMock = null!;
    private Game _game = null!;

    [SetUp]
    public void SetUp()
    {
        _engineMock = new Mock<IEngine>();
        _uiMock = new Mock<IUserInterface>();

        _engineMock.Setup(e => e.GetHighScore()).Returns(120);
        _engineMock.Setup(e => e.GetAccount()).Returns(new Account
        {
            TreasuryBalance = 1000,
            MonthlyCosts = 60,
            SwissBankAccountBalance = 0
        });
        _engineMock.Setup(e => e.GetPoliceReport()).Returns(new PoliceReport
        {
            Month = 1,
            Groups = Array.AsReadOnly(Array.Empty<Group>()),
            PlayerStrength = 4,
            MonthlyRevolutionStrength = 10
        });
        _engineMock.Setup(e => e.GetMonth()).Returns(1);
        _engineMock.Setup(e => e.SelectRandomUnusedAudienceRequest())
            .Returns(new Audience(GroupType.Army, 100, 10, "MMMMMMMM", "MMMMMMMM", "INTRODUCE CONSCRIPTION"));
        _engineMock.Setup(e => e.CanAfford(It.IsAny<GameAction>())).Returns(true);
        _engineMock.Setup(e => e.RequestPoliceReport()).Returns(new PoliceReportRequest
        {
            HasEnoughBalance = true,
            IsPlayerPopularWithSecretPolice = true,
            HasPoliceEnoughStrength = true,
            PolicePopularity = 7,
            PoliceStrength = 6
        });
        _engineMock.Setup(e => e.GetCurrentScore()).Returns(new Score
        {
            TotalScore = 250,
            HighestScore = 250
        });

        _uiMock.Setup(u => u.DisplayAdviceRequestDialog()).Returns(DialogResult.No);
        _uiMock.Setup(u => u.DisplayAudienceDecisionDialog(It.IsAny<Audience>())).Returns(DialogResult.Yes);
        _uiMock.Setup(u => u.DisplayPoliceReportRequestDialog(It.IsAny<PoliceReportRequest>())).Returns(DialogResult.No);
        _uiMock.Setup(u => u.DisplayPresidentialDecisionMainDialog()).Returns(DecisionType.None);
        _uiMock.Setup(u => u.DisplayEscapeAttemptDialog()).Returns(DialogResult.No);

        _game = new Game(_engineMock.Object, _uiMock.Object);
    }

    [Test]
    public void PlaySingleGame_WhenAssassinationSucceeds_AcceptsAudienceKillsPlayerAndSavesHighScore()
    {
        _uiMock.Setup(u => u.DisplayAdviceRequestDialog()).Returns(DialogResult.Yes);
        _uiMock.Setup(u => u.DisplayAudienceDecisionDialog(It.IsAny<Audience>())).Returns(DialogResult.Yes);
        _engineMock.Setup(e => e.ShouldAssassinationAttemptHappen()).Returns((true, GroupType.Guerillas));
        _engineMock.Setup(e => e.GetAssassinationGroupName(GroupType.Guerillas)).Returns("THE GUERILLAS");
        _engineMock.Setup(e => e.IsAssassinationSuccessful()).Returns(true);

        _game.PlaySingleGame();

        _engineMock.Verify(e => e.Initialise(), Times.Once);
        _uiMock.Verify(u => u.Initialise(), Times.Never);
        _uiMock.Verify(u => u.DisplayIntroScreen(), Times.Once);
        _uiMock.Verify(u => u.DisplayTitleScreen(), Times.Once);
        _uiMock.Verify(u => u.DisplayWelcomeScreen(120), Times.Once);
        _uiMock.Verify(u => u.DisplayAdviceScreen(It.IsAny<Audience>()), Times.Once);
        _engineMock.Verify(e => e.AcceptAudienceRequest(It.IsAny<Audience>()), Times.Once);
        _uiMock.Verify(u => u.DisplayAssassinationAttempt("THE GUERILLAS"), Times.Once);
        _uiMock.Verify(u => u.DisplayAssassinationSucceededScreen(), Times.Once);
        _engineMock.Verify(e => e.KillPlayer(), Times.Once);
        _uiMock.Verify(u => u.DisplayEndScreen(It.IsAny<Score>()), Times.Once);
        _engineMock.Verify(e => e.SaveHighScore(), Times.Once);
        _uiMock.Verify(u => u.DisplayFinalPoliceReportScreen(It.IsAny<PoliceReport>()), Times.Once);
    }

    [Test]
    public void PlaySingleGame_WhenAudienceUnaffordableAndWarLostWithoutHelicopter_RefusesAudienceAndExecutesPlayer()
    {
        var warStats = new WarStats { RitimbanStrength = 10, LeftotanStrength = 18 };
        _engineMock.Setup(e => e.CanAfford(It.IsAny<GameAction>())).Returns(false);
        _engineMock.Setup(e => e.ShouldAssassinationAttemptHappen()).Returns((false, null));
        _engineMock.Setup(e => e.DoesConflictExist()).Returns(true);
        _engineMock.Setup(e => e.ShouldWarHappen()).Returns(true);
        _engineMock.Setup(e => e.BeginInvasion()).Returns(warStats);
        _engineMock.Setup(e => e.ExecuteWar(warStats)).Returns(false);
        _engineMock.Setup(e => e.HasPlayerPurchasedHelicopter()).Returns(false);

        _game.PlaySingleGame();

        _uiMock.Verify(u => u.DisplayAudienceInsufficientFundsScreen(), Times.Once);
        _engineMock.Verify(e => e.RefuseAudienceRequest(It.IsAny<Audience>()), Times.Once);
        _uiMock.Verify(u => u.DisplayAudienceDecisionDialog(It.IsAny<Audience>()), Times.Never);
        _uiMock.Verify(u => u.DisplayLeftotoInvadesScreen(warStats), Times.Once);
        _uiMock.Verify(u => u.DisplayWarLostScreen(), Times.Once);
        _uiMock.Verify(u => u.DisplayWarExecutionScreen(), Times.Once);
        _engineMock.Verify(e => e.KillPlayer(), Times.Once);
        _uiMock.Verify(u => u.DisplayEndScreen(It.IsAny<Score>()), Times.Once);
    }

    [Test]
    public void PlaySingleGame_WhenBankruptAndNewsOccursBeforeRevolutionOverthrowsPlayer_ProcessesFullTurnAndEndsGame()
    {
        var news = new News(100, 0, "MMMMMMMM", "MMMMMMMM", "PRESIDENT'S STATUE TOPPLED");
        var revolutionState = new RevolutionState
        {
            PlayerStrength = 4,
            AllyName = string.Empty,
            AllyStrength = 0,
            RevolutionaryStrength = 14
        };

        _engineMock.Setup(e => e.IsGovernmentBankrupt()).Returns(true);
        _engineMock.Setup(e => e.ShouldAssassinationAttemptHappen()).Returns((false, null));
        _engineMock.Setup(e => e.DoesConflictExist()).Returns(false);
        _engineMock.Setup(e => e.ShouldNewsHappen()).Returns(true);
        _engineMock.Setup(e => e.SelectRandomUnusedNews()).Returns(news);
        _engineMock.Setup(e => e.TryTriggerRevoltGroup()).Returns(true);
        _uiMock.Setup(u => u.DisplayEscapeAttemptDialog()).Returns(DialogResult.No);
        _engineMock.Setup(e => e.FindPossibleAlliesForPlayer()).Returns(new Dictionary<int, Group>());
        _engineMock.Setup(e => e.GetRevolutionState()).Returns(revolutionState);
        _engineMock.Setup(e => e.DoesRevolutionSucceed()).Returns(true);

        _game.PlaySingleGame();

        _uiMock.Verify(u => u.DisplayBankruptcyScreen(), Times.Once);
        _engineMock.Verify(e => e.ApplyBankruptcyEffects(), Times.Once);
        _uiMock.Verify(u => u.DisplayNewsScreen("PRESIDENT'S STATUE TOPPLED"), Times.Once);
        _engineMock.Verify(e => e.ApplyNewsEffects(news), Times.Once);
        _uiMock.Verify(u => u.DisplayRevolutionScreen(), Times.Once);
        _uiMock.Verify(u => u.DisplayRevolutionNoAlliesScreen(), Times.Once);
        _uiMock.Verify(u => u.DisplayRevolutionStartedScreen(revolutionState), Times.Once);
        _uiMock.Verify(u => u.DisplayRevolutionOverthrownScreen(), Times.Once);
        _engineMock.Verify(e => e.KillPlayer(), Times.Once);
        _uiMock.Verify(u => u.DisplayEndScreen(It.IsAny<Score>()), Times.Once);
        _engineMock.Verify(e => e.SaveHighScore(), Times.Once);
        _uiMock.Verify(u => u.DisplayFinalPoliceReportScreen(It.IsAny<PoliceReport>()), Times.Once);
    }

    [Test]
    public void PlaySingleGame_WhenRevolutionCrushedInMonthOneAndAssassinationSucceedsInMonthTwo_AdvancesTwoMonths()
    {
        var revolutionState = new RevolutionState
        {
            PlayerStrength = 12,
            AllyName = "THE ARMY",
            AllyStrength = 8,
            RevolutionaryStrength = 10
        };

        _engineMock.SetupSequence(e => e.ShouldAssassinationAttemptHappen())
            .Returns((false, null))
            .Returns((true, GroupType.Army));
        _engineMock.Setup(e => e.GetAssassinationGroupName(GroupType.Army)).Returns("THE ARMY");
        _engineMock.Setup(e => e.IsAssassinationSuccessful()).Returns(true);
        _engineMock.Setup(e => e.TryTriggerRevoltGroup()).Returns(true);
        _engineMock.Setup(e => e.FindPossibleAlliesForPlayer()).Returns(new Dictionary<int, Group>());
        _engineMock.Setup(e => e.GetRevolutionState()).Returns(revolutionState);
        _engineMock.Setup(e => e.DoesRevolutionSucceed()).Returns(false);
        _uiMock.Setup(u => u.DisplayRevolutionCrushedDialog()).Returns(DialogResult.Yes);

        _game.PlaySingleGame();

        _engineMock.Verify(e => e.AdvanceMonth(), Times.Exactly(2));
        _engineMock.Verify(e => e.PunishRevolutionaries(), Times.Once);
        _engineMock.Verify(e => e.ApplyRevolutionCrushedEffects(), Times.Once);
        _uiMock.Verify(u => u.DisplayAssassinationSucceededScreen(), Times.Once);
        _uiMock.Verify(u => u.DisplayEndScreen(It.IsAny<Score>()), Times.Once);
    }
}
