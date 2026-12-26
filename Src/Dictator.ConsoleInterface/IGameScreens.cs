using System.Collections.Generic;
using System.Threading.Tasks;
using Dictator.ConsoleInterface.Common;
using Dictator.Core.Models;

namespace Dictator.ConsoleInterface;

/// <summary>
///     The screens the game loop shows, as seen by <see cref="GameLoop"/>. Each one returns once the player has moved
///     on, and a question returns the player's answer. The console edition waits for keys inside its screens
///     (<see cref="ConsoleGameScreens"/>); the web edition draws, then waits for a key without blocking the browser.
/// </summary>
public interface IGameScreens
{
    void Initialise();

    Task DisplayIntroScreenAsync();
    Task DisplayWelcomeScreenAsync(int highscore);
    Task DisplayTitleScreenAsync();
    Task DisplayAccountScreenAsync(Account account);
    Task<DialogResult> DisplayPoliceReportRequestDialogAsync(PoliceReportRequest policeReportRequest);
    Task DisplayPoliceReportScreenAsync(PoliceReport policeReport);
    Task DisplayFinalPoliceReportScreenAsync(PoliceReport policeReport);
    Task DisplayAudienceScreenAsync(Audience audience);
    Task<DialogResult> DisplayAudienceDecisionDialogAsync(Audience audience);
    Task DisplayAudienceInsufficientFundsScreenAsync();
    Task<DialogResult> DisplayAdviceRequestDialogAsync();
    Task DisplayAdviceScreenAsync(Audience audience);
    Task DisplayAdviceScreenAsync(Decision decision);
    Task DisplayBankruptcyScreenAsync();
    Task DisplayNewsScreenAsync(string headline);
    Task DisplayMonthScreenAsync(int month);
    Task<DecisionType> DisplayPresidentialDecisionMainDialogAsync();
    Task<int> DisplayPresidentialDecisionSubDialogAsync(Decision[] decisions);
    Task<DialogResult> DisplayPresidentialDecisionActionDialogAsync(Decision decision);
    Task DisplayDecisionInsufficientFundsScreenAsync(Decision decision, bool isRussianLoanAvailable, bool isAmericanLoanAvailable);
    /// <param name="country">The country asked, for editions that play its tune.</param>
    Task DisplayLoanApplicationScreenAsync(LenderCountry country);
    Task DisplayLoanApplicationResultScreenAsync(LoanApplicationResult loanApplicationResult);
    Task DisplayTransferToSwissBankAccountAsync(SwissBankAccountTransfer swissBankAccountTransfer, Account account);
    Task DisplayAssassinationAttemptAsync(string groupName);
    Task DisplayAssassinationFailedScreenAsync();
    Task DisplayAssassinationSucceededScreenAsync();
    Task DisplayRevolutionScreenAsync();
    Task DisplayRevolutionStartedScreenAsync(RevolutionState revolutionState);
    Task<int> DisplayRevolutionAskForHelpDialogAsync(Revolutionary revolutionary, Dictionary<int, Group> possibleAllies);
    Task DisplayRevolutionNoAlliesScreenAsync();
    Task DisplayRevolutionAllyLowPopularityScreenAsync();
    Task<DialogResult> DisplayRevolutionCrushedDialogAsync();
    Task DisplayRevolutionOverthrownScreenAsync();
    Task DisplayWarThreatScreenAsync();
    Task DisplayLeftotoInvadesScreenAsync(WarStats warStats);
    Task DisplayWarLostScreenAsync();
    Task DisplayWarWonScreenAsync();
    Task<DialogResult> DisplayEscapeAttemptDialogAsync();
    Task DisplayHelicopterEscapeScreenAsync();
    Task DisplayHelicopterWontStartScreenAsync();
    Task DisplayEscapeToLeftotoScreenAsync();
    Task DisplayGuerillasCelebratingScreenAsync();
    Task DisplayGuerillasMissedScreenAsync();
    Task DisplayHelicopterEngineFailureAsync();
    Task DisplayWarExecutionScreenAsync();
    Task DisplayEndScreenAsync(Score score);
}
