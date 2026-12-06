using Dictator.ConsoleInterface;
using Dictator.Core;
using Dictator.Core.Models;
using Dictator.Web.Services;
using Microsoft.JSInterop;
using Microsoft.JSInterop.Infrastructure;

namespace Dictator.ConsoleInterfaces.Tests.Spectrum;

[TestFixture]
public class WebGameRunnerTests
{
    private Mock<IEngine> _engineMock = null!;
    private Mock<IUserInterface> _uiMock = null!;
    private Mock<IJSRuntime> _jsMock = null!;
    private WebSpectrumConsoleService _console = null!;
    private WebGameRunner _runner = null!;

    [SetUp]
    public void SetUp()
    {
        _engineMock = new Mock<IEngine>();
        _uiMock = new Mock<IUserInterface>();
        _jsMock = new Mock<IJSRuntime>();
        _console = new WebSpectrumConsoleService();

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

        _runner = new WebGameRunner(_engineMock.Object, _uiMock.Object, _console, _jsMock.Object);
    }

    [Test]
    public async Task PlaySingleGameAsync_WhenAssassinationSucceeds_SyncsStoredHighScorePlaysAudioAndRendersFinalReport()
    {
        var score = new Score
        {
            TotalScore = 85,
            HighestScore = 120,
            PointsForStayingAlive = 0
        };

        _jsMock.Setup(j => j.InvokeAsync<int>("spectrumDisplay.getHighScore", It.IsAny<object?[]?>()))
            .ReturnsAsync(400);
        _engineMock.Setup(e => e.ShouldAssassinationAttemptHappen()).Returns((true, GroupType.Guerillas));
        _engineMock.Setup(e => e.GetAssassinationGroupName(GroupType.Guerillas)).Returns("THE GUERILLAS");
        _engineMock.Setup(e => e.IsAssassinationSuccessful()).Returns(true);
        _engineMock.Setup(e => e.GetCurrentScore()).Returns(score);

        QueueKeys(
            ConsoleKey.Spacebar, // Intro
            ConsoleKey.Spacebar, // Title
            ConsoleKey.Spacebar, // Welcome
            ConsoleKey.Spacebar, // Account
            ConsoleKey.Spacebar, // Police Report
            ConsoleKey.Spacebar, // Month 1
            ConsoleKey.Spacebar, // Audience screen
            ConsoleKey.Y,        // Accept advice
            ConsoleKey.Spacebar, // Advice screen
            ConsoleKey.Y,        // Accept audience petition
            ConsoleKey.Spacebar, // Account screen
            ConsoleKey.Spacebar, // Assassination attempt
            ConsoleKey.Spacebar, // Assassination succeeded
            ConsoleKey.Spacebar, // End screen
            ConsoleKey.Spacebar  // Final Police Report
        );

        await _runner.PlaySingleGameAsync().WaitAsync(TimeSpan.FromSeconds(5));

        _uiMock.Verify(u => u.DisplayWelcomeScreen(400), Times.Once);
        _engineMock.Verify(e => e.AcceptAudienceRequest(It.IsAny<Audience>()), Times.Once);
        _engineMock.Verify(e => e.KillPlayer(), Times.Once);
        Assert.That(score.HighestScore, Is.EqualTo(400));

        _jsMock.Verify(j => j.InvokeAsync<IJSVoidResult>("spectrumDisplay.startAnthem", It.IsAny<object?[]?>()), Times.Once);
        _jsMock.Verify(j => j.InvokeAsync<IJSVoidResult>("spectrumDisplay.stopAnthem", It.IsAny<object?[]?>()), Times.Once);
        _jsMock.Verify(j => j.InvokeAsync<IJSVoidResult>(
            "spectrumDisplay.playEffect",
            It.Is<object?[]?>(args => args != null && args.Length == 1 && (string?)args[0] == "dead")), Times.Once);
        _jsMock.Verify(j => j.InvokeAsync<IJSVoidResult>(
            "spectrumDisplay.playEffect",
            It.Is<object?[]?>(args => args != null && args.Length == 1 && (string?)args[0] == "funeral")), Times.Once);
        _jsMock.Verify(j => j.InvokeAsync<IJSVoidResult>(
            "spectrumDisplay.setHighScore",
            It.Is<object?[]?>(args => args != null && args.Length == 1 && (int)args[0]! == 400)), Times.Once);

        _uiMock.Verify(u => u.DisplayFinalPoliceReportScreen(It.IsAny<PoliceReport>()), Times.Once);
    }

    [Test]
    public async Task PlaySingleGameAsync_WhenSwissTransferChosenAndPlayerEscapesByHelicopter_SavesNewHighScoreWithoutFuneral()
    {
        var swissDecision = new Dictator.Core.Models.Decision(
            DecisionType.RaiseSomeCash,
            DecisionSubType.TransferToSwissAccount,
            0,
            0,
            "MMMMMMMM",
            "MMMMMMMM",
            "OPEN A SWISS BANK ACCOUNT");
        var transfer = new SwissBankAccountTransfer { TreasuryPreviousBalance = 1000, AmountStolen = 500 };
        var score = new Score
        {
            TotalScore = 320,
            HighestScore = 150,
            PointsForStayingAlive = 10
        };

        _jsMock.Setup(j => j.InvokeAsync<int>("spectrumDisplay.getHighScore", It.IsAny<object?[]?>()))
            .ReturnsAsync(150);
        _engineMock.Setup(e => e.ShouldAssassinationAttemptHappen()).Returns((false, null));
        _engineMock.Setup(e => e.DoesConflictExist()).Returns(false);
        _engineMock.Setup(e => e.GetDecisionsByType(DecisionType.RaiseSomeCash)).Returns(new[] { swissDecision });
        _engineMock.Setup(e => e.DoesPresidentialOptionExistAndIsAvailable(DecisionType.RaiseSomeCash, 1)).Returns(true);
        _engineMock.Setup(e => e.GetDecisionByTypeAndIndex(DecisionType.RaiseSomeCash, 1)).Returns(swissDecision);
        _engineMock.Setup(e => e.TransferToSwissBankAccount()).Returns(transfer);
        _engineMock.Setup(e => e.ShouldNewsHappen()).Returns(false);
        _engineMock.Setup(e => e.TryTriggerRevoltGroup()).Returns(true);
        _engineMock.Setup(e => e.HasPlayerPurchasedHelicopter()).Returns(true);
        _engineMock.Setup(e => e.IsPlayerAbleToEscapeByHelicopter()).Returns(true);
        _engineMock.Setup(e => e.GetCurrentScore()).Returns(score);

        QueueKeys(
            ConsoleKey.Spacebar, // Intro
            ConsoleKey.Spacebar, // Title
            ConsoleKey.Spacebar, // Welcome
            ConsoleKey.Spacebar, // Account
            ConsoleKey.Spacebar, // Police Report
            ConsoleKey.Spacebar, // Month 1
            ConsoleKey.Spacebar, // Audience screen
            ConsoleKey.N,        // Decline advice
            ConsoleKey.N,        // Refuse audience petition
            ConsoleKey.Spacebar, // Account screen
            ConsoleKey.N,        // Decline first Police Report
            ConsoleKey.D4,       // Main decision menu: RaiseSomeCash
            ConsoleKey.D1,       // Sub decision menu: option 1 (Swiss account)
            ConsoleKey.Spacebar, // Swiss transfer screen
            ConsoleKey.N,        // Decline second Police Report
            ConsoleKey.Spacebar, // Revolution screen
            ConsoleKey.Y,        // Attempt escape
            ConsoleKey.Spacebar, // Helicopter escape screen
            ConsoleKey.Spacebar, // End screen
            ConsoleKey.Spacebar  // Final Police Report
        );

        await _runner.PlaySingleGameAsync().WaitAsync(TimeSpan.FromSeconds(5));

        _engineMock.Verify(e => e.TransferToSwissBankAccount(), Times.Once);
        _uiMock.Verify(u => u.DisplayTransferToSwissBankAccount(transfer, It.IsAny<Account>()), Times.Once);
        _uiMock.Verify(u => u.DisplayHelicopterEscapeScreen(), Times.Once);
        _engineMock.Verify(e => e.KillPlayer(), Times.Never);

        _jsMock.Verify(j => j.InvokeAsync<IJSVoidResult>(
            "spectrumDisplay.playEffect",
            It.Is<object?[]?>(args => args != null && args.Length == 1 && (string?)args[0] == "funeral")), Times.Never);
        _jsMock.Verify(j => j.InvokeAsync<IJSVoidResult>(
            "spectrumDisplay.setHighScore",
            It.Is<object?[]?>(args => args != null && args.Length == 1 && (int)args[0]! == 320)), Times.Once);
    }

    [Test]
    public async Task PlaySingleGameAsync_WhenJsInteropThrowsException_ContinuesGracefullyAndCompletesGame()
    {
        _jsMock.Setup(j => j.InvokeAsync<int>(It.IsAny<string>(), It.IsAny<object?[]?>()))
            .ThrowsAsync(new JSException("localStorage unavailable"));
        _jsMock.Setup(j => j.InvokeAsync<IJSVoidResult>(It.IsAny<string>(), It.IsAny<object?[]?>()))
            .ThrowsAsync(new JSException("WebAudio unavailable"));

        _engineMock.Setup(e => e.ShouldAssassinationAttemptHappen()).Returns((true, GroupType.Army));
        _engineMock.Setup(e => e.GetAssassinationGroupName(GroupType.Army)).Returns("THE ARMY");
        _engineMock.Setup(e => e.IsAssassinationSuccessful()).Returns(true);
        _engineMock.Setup(e => e.GetCurrentScore()).Returns(new Score { TotalScore = 90, HighestScore = 120 });

        QueueKeys(
            ConsoleKey.Spacebar, // Intro
            ConsoleKey.Spacebar, // Title
            ConsoleKey.Spacebar, // Welcome
            ConsoleKey.Spacebar, // Account
            ConsoleKey.Spacebar, // Police Report
            ConsoleKey.Spacebar, // Month 1
            ConsoleKey.Spacebar, // Audience screen
            ConsoleKey.N,        // Decline advice
            ConsoleKey.N,        // Refuse audience petition
            ConsoleKey.Spacebar, // Account screen
            ConsoleKey.Spacebar, // Assassination attempt
            ConsoleKey.Spacebar, // Assassination succeeded
            ConsoleKey.Spacebar, // End screen
            ConsoleKey.Spacebar  // Final Police Report
        );

        await _runner.PlaySingleGameAsync().WaitAsync(TimeSpan.FromSeconds(5));

        _uiMock.Verify(u => u.DisplayWelcomeScreen(120), Times.Once);
        _engineMock.Verify(e => e.SaveHighScore(), Times.Once);
    }

    /// <summary>
    ///     Scripts the player's key presses. Each key is pressed only when the game is waiting for one, as a real
    ///     player would, because decision prompts discard keys pressed before the question was shown.
    /// </summary>
    private void QueueKeys(params ConsoleKey[] keys)
    {
        var script = new Queue<ConsoleKey>(keys);

        _console.OnWaitingForKeyChanged += isWaiting =>
        {
            if (isWaiting && script.Count > 0)
            {
                _console.SubmitKey(script.Dequeue());
            }
        };
    }
}
