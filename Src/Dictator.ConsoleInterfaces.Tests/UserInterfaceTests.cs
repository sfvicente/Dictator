using System.Collections.Generic;
using Dictator.ConsoleInterface;
using Dictator.ConsoleInterface.Assassination;
using Dictator.ConsoleInterface.Common;
using Dictator.ConsoleInterface.Decisions;
using Dictator.ConsoleInterface.Escape;
using Dictator.ConsoleInterface.Events;
using Dictator.ConsoleInterface.Police;
using Dictator.ConsoleInterface.PresidentialDecision;
using Dictator.ConsoleInterface.Revolution;
using Dictator.ConsoleInterface.Start;
using Dictator.ConsoleInterface.Treasury;
using Dictator.ConsoleInterface.War;
using Dictator.Core.Models;

namespace Dictator.ConsoleInterfaces.Tests;

[TestFixture]
public class UserInterfaceTests
{
    private Mock<IConsoleService> _consoleServiceMock;
    private Mock<IIntroScreen> _introScreenMock;
    private Mock<IWelcomeScreen> _welcomeScreenMock;
    private Mock<ITitleScreen> _titleScreenMock;
    private Mock<ITreasuryReportScreen> _treasuryReportScreenMock;
    private Mock<IBankruptcyScreen> _bankruptcyScreenMock;
    private Mock<IPoliceReportRequestDialog> _policeReportRequestDialogMock;
    private Mock<IPoliceReportScreen> _policeReportScreenMock;
    private Mock<IAudienceScreen> _audienceScreenMock;
    private Mock<IAudienceDecisionDialog> _audienceDecisionDialogMock;
    private Mock<IAdviceRequestDialog> _adviceRequestDialogMock;
    private Mock<IAdviceScreen> _adviceScreenMock;
    private Mock<INewsflashScreen> _newsflashScreenMock;
    private Mock<IMonthScreen> _monthScreenMock;
    private Mock<IPresidentialDecisionMainDialog> _presidentialDecisionMainDialogMock;
    private Mock<IPresidentialDecisionSubDialog> _presidentialDecisionSubDialogMock;
    private Mock<IPresidentialDecisionActionDialog> _presidentialDecisionActionDialogMock;
    private Mock<ILoanApplicationScreen> _loanApplicationScreenMock;
    private Mock<ILoanApplicationResultScreen> _loanApplicationResultScreenMock;
    private Mock<ITransferToSwissBankAccountScreen> _transferToSwissBankAccountScreenMock;
    private Mock<IAssassinationScreen> _assassinationScreenMock;
    private Mock<IAssassinationSucceededScreen> _assassinationSucceededScreenMock;
    private Mock<IAssassinationFailedScreen> _assassinationFailedScreenMock;
    private Mock<IRevolutionScreen> _revolutionScreenMock;
    private Mock<IRevolutionStartedScreen> _revolutionStartedScreenMock;
    private Mock<IRevolutionAskForHelpDialog> _revolutionAskForHelpDialogMock;
    private Mock<IRevolutionNoAlliesScreen> _revolutionNoAlliesScreenMock;
    private Mock<IRevolutionAllyLowPopularityScreen> _revolutionAllyLowPopularityScreenMock;
    private Mock<IRevolutionCrushedDialog> _revolutionCrushedDialogMock;
    private Mock<IRevolutionOverthrownScreen> _revolutionOverthrownScreenMock;
    private Mock<IWarThreatScreen> _warThreatScreenMock;
    private Mock<IWarLeftotoInvadesScreen> _leftotoInvadesScreenMock;
    private Mock<IWarLostScreen> _warLostScreenMock;
    private Mock<IWarWonScreen> _warWonScreenMock;
    private Mock<IEscapeAttemptDialog> _escapeAttemptDialogMock;
    private Mock<IHelicopterEscapeScreen> _helicopterEscapeScreenMock;
    private Mock<IHelicopterWontStartScreen> _helicopterWontStartScreenMock;
    private Mock<IEscapeToLeftotoScreen> _escapeToLeftotoScreenMock;
    private Mock<IGuerillasCelebratingScreen> _guerillasCelebratingScreenMock;
    private Mock<IGuerillasMissedScreen> _guerillasMissedScreenMock;
    private Mock<IHelicopterEngineFailureScreen> _helicopterEngineFailureScreenMock;
    private Mock<IWarExecutionScreen> _warExecutionScreenMock;
    private Mock<IEndScreen> _endScreenMock;
    private UserInterface _userInterface;

    [SetUp]
    public void SetUp()
    {
        _consoleServiceMock = new Mock<IConsoleService>();
        _introScreenMock = new Mock<IIntroScreen>();
        _welcomeScreenMock = new Mock<IWelcomeScreen>();
        _titleScreenMock = new Mock<ITitleScreen>();
        _treasuryReportScreenMock = new Mock<ITreasuryReportScreen>();
        _bankruptcyScreenMock = new Mock<IBankruptcyScreen>();
        _policeReportRequestDialogMock = new Mock<IPoliceReportRequestDialog>();
        _policeReportScreenMock = new Mock<IPoliceReportScreen>();
        _audienceScreenMock = new Mock<IAudienceScreen>();
        _audienceDecisionDialogMock = new Mock<IAudienceDecisionDialog>();
        _adviceRequestDialogMock = new Mock<IAdviceRequestDialog>();
        _adviceScreenMock = new Mock<IAdviceScreen>();
        _newsflashScreenMock = new Mock<INewsflashScreen>();
        _monthScreenMock = new Mock<IMonthScreen>();
        _presidentialDecisionMainDialogMock = new Mock<IPresidentialDecisionMainDialog>();
        _presidentialDecisionSubDialogMock = new Mock<IPresidentialDecisionSubDialog>();
        _presidentialDecisionActionDialogMock = new Mock<IPresidentialDecisionActionDialog>();
        _loanApplicationScreenMock = new Mock<ILoanApplicationScreen>();
        _loanApplicationResultScreenMock = new Mock<ILoanApplicationResultScreen>();
        _transferToSwissBankAccountScreenMock = new Mock<ITransferToSwissBankAccountScreen>();
        _assassinationScreenMock = new Mock<IAssassinationScreen>();
        _assassinationSucceededScreenMock = new Mock<IAssassinationSucceededScreen>();
        _assassinationFailedScreenMock = new Mock<IAssassinationFailedScreen>();
        _revolutionScreenMock = new Mock<IRevolutionScreen>();
        _revolutionStartedScreenMock = new Mock<IRevolutionStartedScreen>();
        _revolutionAskForHelpDialogMock = new Mock<IRevolutionAskForHelpDialog>();
        _revolutionNoAlliesScreenMock = new Mock<IRevolutionNoAlliesScreen>();
        _revolutionAllyLowPopularityScreenMock = new Mock<IRevolutionAllyLowPopularityScreen>();
        _revolutionCrushedDialogMock = new Mock<IRevolutionCrushedDialog>();
        _revolutionOverthrownScreenMock = new Mock<IRevolutionOverthrownScreen>();
        _warThreatScreenMock = new Mock<IWarThreatScreen>();
        _leftotoInvadesScreenMock = new Mock<IWarLeftotoInvadesScreen>();
        _warLostScreenMock = new Mock<IWarLostScreen>();
        _warWonScreenMock = new Mock<IWarWonScreen>();
        _escapeAttemptDialogMock = new Mock<IEscapeAttemptDialog>();
        _helicopterEscapeScreenMock = new Mock<IHelicopterEscapeScreen>();
        _helicopterWontStartScreenMock = new Mock<IHelicopterWontStartScreen>();
        _escapeToLeftotoScreenMock = new Mock<IEscapeToLeftotoScreen>();
        _guerillasCelebratingScreenMock = new Mock<IGuerillasCelebratingScreen>();
        _guerillasMissedScreenMock = new Mock<IGuerillasMissedScreen>();
        _helicopterEngineFailureScreenMock = new Mock<IHelicopterEngineFailureScreen>();
        _warExecutionScreenMock = new Mock<IWarExecutionScreen>();
        _endScreenMock = new Mock<IEndScreen>();

        _userInterface = new UserInterface(
            _consoleServiceMock.Object,
            _introScreenMock.Object,
            _welcomeScreenMock.Object,
            _titleScreenMock.Object,
            _treasuryReportScreenMock.Object,
            _bankruptcyScreenMock.Object,
            _policeReportRequestDialogMock.Object,
            _policeReportScreenMock.Object,
            _audienceScreenMock.Object,
            _audienceDecisionDialogMock.Object,
            _adviceRequestDialogMock.Object,
            _adviceScreenMock.Object,
            _newsflashScreenMock.Object,
            _monthScreenMock.Object,
            _presidentialDecisionMainDialogMock.Object,
            _presidentialDecisionSubDialogMock.Object,
            _presidentialDecisionActionDialogMock.Object,
            _loanApplicationScreenMock.Object,
            _loanApplicationResultScreenMock.Object,
            _transferToSwissBankAccountScreenMock.Object,
            _assassinationScreenMock.Object,
            _assassinationSucceededScreenMock.Object,
            _assassinationFailedScreenMock.Object,
            _revolutionScreenMock.Object,
            _revolutionStartedScreenMock.Object,
            _revolutionAskForHelpDialogMock.Object,
            _revolutionNoAlliesScreenMock.Object,
            _revolutionAllyLowPopularityScreenMock.Object,
            _revolutionCrushedDialogMock.Object,
            _revolutionOverthrownScreenMock.Object,
            _warThreatScreenMock.Object,
            _leftotoInvadesScreenMock.Object,
            _warLostScreenMock.Object,
            _warWonScreenMock.Object,
            _escapeAttemptDialogMock.Object,
            _helicopterEscapeScreenMock.Object,
            _helicopterWontStartScreenMock.Object,
            _escapeToLeftotoScreenMock.Object,
            _guerillasCelebratingScreenMock.Object,
            _guerillasMissedScreenMock.Object,
            _helicopterEngineFailureScreenMock.Object,
            _warExecutionScreenMock.Object,
            _endScreenMock.Object);
    }

    [Test]
    public void DisplayStartAndTreasuryScreens_DelegatesToInjectedScreens()
    {
        var account = new Account();

        _userInterface.Initialise();
        _userInterface.DisplayIntroScreen();
        _userInterface.DisplayTitleScreen();
        _userInterface.DisplayWelcomeScreen(100);
        _userInterface.DisplayAccountScreen(account);
        _userInterface.DisplayBankruptcyScreen();

        _consoleServiceMock.Verify(c => c.Initialise(), Times.Once);
        _introScreenMock.Verify(s => s.Show(), Times.Once);
        _titleScreenMock.Verify(s => s.Show(), Times.Once);
        _welcomeScreenMock.Verify(s => s.Show(100), Times.Once);
        _treasuryReportScreenMock.Verify(s => s.Show(account), Times.Once);
        _bankruptcyScreenMock.Verify(s => s.Show(), Times.Once);
    }

    [Test]
    public void DisplayDecisionAudienceAndEventScreens_DelegatesToInjectedScreens()
    {
        var audience = new Audience(GroupType.Army, 0, 0, "MMMMMMMM", "MMMMMM", "Text");
        var decision = new Dictator.Core.Models.Decision(DecisionType.PleaseAGroup, DecisionSubType.None, 0, 0, "MMMMMMMM", "MMMMMM", "Text");

        _userInterface.DisplayAudienceScreen(audience);
        _userInterface.DisplayAudienceDecisionDialog(audience);
        _userInterface.DisplayAudienceInsufficientFundsScreen();
        _userInterface.DisplayAdviceRequestDialog();
        _userInterface.DisplayAdviceScreen(audience);
        _userInterface.DisplayAdviceScreen(decision);
        _userInterface.DisplayMonthScreen(5);
        _userInterface.DisplayNewsScreen("Headline");
        _userInterface.DisplayDecisionInsufficientFundsScreen(decision, true, false);

        _audienceScreenMock.Verify(s => s.Show(audience), Times.Once);
        _audienceDecisionDialogMock.Verify(s => s.Show(audience), Times.Once);
        _audienceDecisionDialogMock.Verify(s => s.ShowInsufficientFunds(), Times.Once);
        _adviceRequestDialogMock.Verify(s => s.Show(), Times.Once);
        _adviceScreenMock.Verify(s => s.Show(audience), Times.Once);
        _adviceScreenMock.Verify(s => s.Show(decision), Times.Once);
        _monthScreenMock.Verify(s => s.Show(5), Times.Once);
        _newsflashScreenMock.Verify(s => s.Show("Headline"), Times.Once);
        _presidentialDecisionActionDialogMock.Verify(s => s.ShowInsufficientFunds(decision, true, false), Times.Once);
    }

    [Test]
    public void DisplayConflictRevolutionAndEscapeScreens_DelegatesToInjectedScreens()
    {
        var revState = new RevolutionState { PlayerStrength = 4 };
        var score = new Score();
        var finalReport = new PoliceReport { Month = 6, Groups = Array.AsReadOnly(Array.Empty<Group>()) };

        _userInterface.DisplayAssassinationAttempt("The ARMY");
        _userInterface.DisplayAssassinationFailedScreen();
        _userInterface.DisplayAssassinationSucceededScreen();
        _userInterface.DisplayRevolutionScreen();
        _userInterface.DisplayRevolutionStartedScreen(revState);
        _userInterface.DisplayWarThreatScreen();
        _userInterface.DisplayWarWonScreen();
        _userInterface.DisplayWarLostScreen();
        _userInterface.DisplayHelicopterEscapeScreen();
        _userInterface.DisplayEndScreen(score);
        _userInterface.DisplayFinalPoliceReportScreen(finalReport);

        _assassinationScreenMock.Verify(s => s.Show("The ARMY"), Times.Once);
        _assassinationFailedScreenMock.Verify(s => s.Show(), Times.Once);
        _assassinationSucceededScreenMock.Verify(s => s.Show(), Times.Once);
        _revolutionScreenMock.Verify(s => s.Show(), Times.Once);
        _revolutionStartedScreenMock.Verify(s => s.Show(revState), Times.Once);
        _warThreatScreenMock.Verify(s => s.Show(), Times.Once);
        _warWonScreenMock.Verify(s => s.Show(), Times.Once);
        _warLostScreenMock.Verify(s => s.Show(), Times.Once);
        _helicopterEscapeScreenMock.Verify(s => s.Show(), Times.Once);
        _endScreenMock.Verify(s => s.Show(score), Times.Once);
        _policeReportScreenMock.Verify(s => s.ShowFinal(finalReport), Times.Once);
    }
}
