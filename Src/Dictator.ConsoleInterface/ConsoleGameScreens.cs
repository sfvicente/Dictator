using System.Collections.Generic;
using System.Threading.Tasks;
using Dictator.ConsoleInterface.Common;
using Dictator.Core.Models;

namespace Dictator.ConsoleInterface;

/// <summary>
///     The console edition's screens for <see cref="GameLoop"/>. They wait for the player's keys themselves, so every
///     call has finished by the time it returns.
/// </summary>
public class ConsoleGameScreens : IGameScreens
{
    private readonly IUserInterface _userInterface;

    public ConsoleGameScreens(IUserInterface userInterface)
    {
        _userInterface = userInterface;
    }

    public void Initialise() => _userInterface.Initialise();

    public Task DisplayIntroScreenAsync()
    {
        _userInterface.DisplayIntroScreen();
        return Task.CompletedTask;
    }

    public Task DisplayWelcomeScreenAsync(int highscore)
    {
        _userInterface.DisplayWelcomeScreen(highscore);
        return Task.CompletedTask;
    }

    public Task DisplayTitleScreenAsync()
    {
        _userInterface.DisplayTitleScreen();
        return Task.CompletedTask;
    }

    public Task DisplayAccountScreenAsync(Account account)
    {
        _userInterface.DisplayAccountScreen(account);
        return Task.CompletedTask;
    }

    public Task<DialogResult> DisplayPoliceReportRequestDialogAsync(PoliceReportRequest policeReportRequest) =>
        Task.FromResult(_userInterface.DisplayPoliceReportRequestDialog(policeReportRequest));

    public Task DisplayPoliceReportScreenAsync(PoliceReport policeReport)
    {
        _userInterface.DisplayPoliceReportScreen(policeReport);
        return Task.CompletedTask;
    }

    public Task DisplayFinalPoliceReportScreenAsync(PoliceReport policeReport)
    {
        _userInterface.DisplayFinalPoliceReportScreen(policeReport);
        return Task.CompletedTask;
    }

    public Task DisplayAudienceScreenAsync(Audience audience)
    {
        _userInterface.DisplayAudienceScreen(audience);
        return Task.CompletedTask;
    }

    public Task<DialogResult> DisplayAudienceDecisionDialogAsync(Audience audience) =>
        Task.FromResult(_userInterface.DisplayAudienceDecisionDialog(audience));

    public Task DisplayAudienceInsufficientFundsScreenAsync()
    {
        _userInterface.DisplayAudienceInsufficientFundsScreen();
        return Task.CompletedTask;
    }

    public Task<DialogResult> DisplayAdviceRequestDialogAsync() =>
        Task.FromResult(_userInterface.DisplayAdviceRequestDialog());

    public Task DisplayAdviceScreenAsync(Audience audience)
    {
        _userInterface.DisplayAdviceScreen(audience);
        return Task.CompletedTask;
    }

    public Task DisplayAdviceScreenAsync(Decision decision)
    {
        _userInterface.DisplayAdviceScreen(decision);
        return Task.CompletedTask;
    }

    public Task DisplayBankruptcyScreenAsync()
    {
        _userInterface.DisplayBankruptcyScreen();
        return Task.CompletedTask;
    }

    public Task DisplayNewsScreenAsync(string headline)
    {
        _userInterface.DisplayNewsScreen(headline);
        return Task.CompletedTask;
    }

    public Task DisplayMonthScreenAsync(int month)
    {
        _userInterface.DisplayMonthScreen(month);
        return Task.CompletedTask;
    }

    public Task<DecisionType> DisplayPresidentialDecisionMainDialogAsync() =>
        Task.FromResult(_userInterface.DisplayPresidentialDecisionMainDialog());

    public Task<int> DisplayPresidentialDecisionSubDialogAsync(Decision[] decisions) =>
        Task.FromResult(_userInterface.DisplayPresidentialDecisionSubDialog(decisions));

    public Task<DialogResult> DisplayPresidentialDecisionActionDialogAsync(Decision decision) =>
        Task.FromResult(_userInterface.DisplayPresidentialDecisionActionDialog(decision));

    public Task DisplayDecisionInsufficientFundsScreenAsync(Decision decision, bool isRussianLoanAvailable, bool isAmericanLoanAvailable)
    {
        _userInterface.DisplayDecisionInsufficientFundsScreen(decision, isRussianLoanAvailable, isAmericanLoanAvailable);
        return Task.CompletedTask;
    }

    public Task DisplayLoanApplicationScreenAsync(LenderCountry country)
    {
        _userInterface.DisplayLoanApplicationScreen();
        return Task.CompletedTask;
    }

    public Task DisplayLoanApplicationResultScreenAsync(LoanApplicationResult loanApplicationResult)
    {
        _userInterface.DisplayLoanApplicationResultScreen(loanApplicationResult);
        return Task.CompletedTask;
    }

    public Task DisplayTransferToSwissBankAccountAsync(SwissBankAccountTransfer swissBankAccountTransfer, Account account)
    {
        _userInterface.DisplayTransferToSwissBankAccount(swissBankAccountTransfer, account);
        return Task.CompletedTask;
    }

    public Task DisplayAssassinationAttemptAsync(string groupName)
    {
        _userInterface.DisplayAssassinationAttempt(groupName);
        return Task.CompletedTask;
    }

    public Task DisplayAssassinationFailedScreenAsync()
    {
        _userInterface.DisplayAssassinationFailedScreen();
        return Task.CompletedTask;
    }

    public Task DisplayAssassinationSucceededScreenAsync()
    {
        _userInterface.DisplayAssassinationSucceededScreen();
        return Task.CompletedTask;
    }

    public Task DisplayRevolutionScreenAsync()
    {
        _userInterface.DisplayRevolutionScreen();
        return Task.CompletedTask;
    }

    public Task DisplayRevolutionStartedScreenAsync(RevolutionState revolutionState)
    {
        _userInterface.DisplayRevolutionStartedScreen(revolutionState);
        return Task.CompletedTask;
    }

    public Task<int> DisplayRevolutionAskForHelpDialogAsync(Revolutionary revolutionary, Dictionary<int, Group> possibleAllies) =>
        Task.FromResult(_userInterface.DisplayRevolutionAskForHelpDialog(revolutionary, possibleAllies));

    public Task DisplayRevolutionNoAlliesScreenAsync()
    {
        _userInterface.DisplayRevolutionNoAlliesScreen();
        return Task.CompletedTask;
    }

    public Task DisplayRevolutionAllyLowPopularityScreenAsync()
    {
        _userInterface.DisplayRevolutionAllyLowPopularityScreen();
        return Task.CompletedTask;
    }

    public Task<DialogResult> DisplayRevolutionCrushedDialogAsync() =>
        Task.FromResult(_userInterface.DisplayRevolutionCrushedDialog());

    public Task DisplayRevolutionOverthrownScreenAsync()
    {
        _userInterface.DisplayRevolutionOverthrownScreen();
        return Task.CompletedTask;
    }

    public Task DisplayWarThreatScreenAsync()
    {
        _userInterface.DisplayWarThreatScreen();
        return Task.CompletedTask;
    }

    public Task DisplayLeftotoInvadesScreenAsync(WarStats warStats)
    {
        _userInterface.DisplayLeftotoInvadesScreen(warStats);
        return Task.CompletedTask;
    }

    public Task DisplayWarLostScreenAsync()
    {
        _userInterface.DisplayWarLostScreen();
        return Task.CompletedTask;
    }

    public Task DisplayWarWonScreenAsync()
    {
        _userInterface.DisplayWarWonScreen();
        return Task.CompletedTask;
    }

    public Task<DialogResult> DisplayEscapeAttemptDialogAsync() =>
        Task.FromResult(_userInterface.DisplayEscapeAttemptDialog());

    public Task DisplayHelicopterEscapeScreenAsync()
    {
        _userInterface.DisplayHelicopterEscapeScreen();
        return Task.CompletedTask;
    }

    public Task DisplayHelicopterWontStartScreenAsync()
    {
        _userInterface.DisplayHelicopterWontStartScreen();
        return Task.CompletedTask;
    }

    public Task DisplayEscapeToLeftotoScreenAsync()
    {
        _userInterface.DisplayEscapeToLeftotoScreen();
        return Task.CompletedTask;
    }

    public Task DisplayGuerillasCelebratingScreenAsync()
    {
        _userInterface.DisplayGuerillasCelebratingScreen();
        return Task.CompletedTask;
    }

    public Task DisplayGuerillasMissedScreenAsync()
    {
        _userInterface.DisplayGuerillasMissedScreen();
        return Task.CompletedTask;
    }

    public Task DisplayHelicopterEngineFailureAsync()
    {
        _userInterface.DisplayHelicopterEngineFailure();
        return Task.CompletedTask;
    }

    public Task DisplayWarExecutionScreenAsync()
    {
        _userInterface.DisplayWarExecutionScreen();
        return Task.CompletedTask;
    }

    public Task DisplayEndScreenAsync(Score score)
    {
        _userInterface.DisplayEndScreen(score);
        return Task.CompletedTask;
    }
}
