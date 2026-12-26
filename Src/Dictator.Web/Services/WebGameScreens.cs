using Dictator.ConsoleInterface;
using Dictator.ConsoleInterface.Common;
using Dictator.Core.Models;
using Microsoft.JSInterop;

namespace Dictator.Web.Services;

/// <summary>
///     The web edition's screens for <see cref="GameLoop"/>. The shared screens only draw in the browser, so each one
///     here draws, plays its sound, and then waits for the player's key without blocking the page. A question turns the
///     key into the answer the console screens would have returned.
/// </summary>
public class WebGameScreens : IGameScreens
{
    private readonly IUserInterface _userInterface;
    private readonly WebSpectrumConsoleService _console;
    private readonly IJSRuntime _js;

    public WebGameScreens(IUserInterface userInterface, WebSpectrumConsoleService console, IJSRuntime js)
    {
        _userInterface = userInterface;
        _console = console;
        _js = js;
    }

    public void Initialise() => _userInterface.Initialise();

    public Task DisplayIntroScreenAsync() => ShowAsync(_userInterface.DisplayIntroScreen);

    public async Task DisplayTitleScreenAsync()
    {
        _userInterface.DisplayTitleScreen();
        await CallSafeAsync("spectrumDisplay.startAnthem");
        await _console.WaitForKeyAsync();
        await CallSafeAsync("spectrumDisplay.stopAnthem");
    }

    // The browser keeps its own high score, which may be higher than this session's.
    public async Task DisplayWelcomeScreenAsync(int highscore)
    {
        int storedHighScore = await GetStoredHighScoreAsync();
        await ShowAsync(() => _userInterface.DisplayWelcomeScreen(Math.Max(highscore, storedHighScore)));
    }

    public Task DisplayAccountScreenAsync(Account account) => ShowAsync(() => _userInterface.DisplayAccountScreen(account));

    // The console screen answers no by itself when a report is not available; here the loop is told the same.
    public async Task<DialogResult> DisplayPoliceReportRequestDialogAsync(PoliceReportRequest policeReportRequest)
    {
        bool isAvailable = policeReportRequest.HasEnoughBalance &&
                           policeReportRequest.IsPlayerPopularWithSecretPolice &&
                           policeReportRequest.HasPoliceEnoughStrength;

        _userInterface.DisplayPoliceReportRequestDialog(policeReportRequest);
        ConsoleKey key = await _console.WaitForDecisionKeyAsync();

        return isAvailable && key == ConsoleKey.Y ? DialogResult.Yes : DialogResult.No;
    }

    public Task DisplayPoliceReportScreenAsync(PoliceReport policeReport) =>
        ShowAsync(() => _userInterface.DisplayPoliceReportScreen(policeReport));

    public Task DisplayFinalPoliceReportScreenAsync(PoliceReport policeReport) =>
        ShowAsync(() => _userInterface.DisplayFinalPoliceReportScreen(policeReport));

    public Task DisplayAudienceScreenAsync(Audience audience) => ShowAsync(() => _userInterface.DisplayAudienceScreen(audience));

    public Task<DialogResult> DisplayAudienceDecisionDialogAsync(Audience audience) =>
        AskYesNoAsync(() => _userInterface.DisplayAudienceDecisionDialog(audience));

    public Task DisplayAudienceInsufficientFundsScreenAsync() => ShowAsync(_userInterface.DisplayAudienceInsufficientFundsScreen);

    public Task<DialogResult> DisplayAdviceRequestDialogAsync() => AskYesNoAsync(() => _userInterface.DisplayAdviceRequestDialog());

    public Task DisplayAdviceScreenAsync(Audience audience) => ShowAsync(() => _userInterface.DisplayAdviceScreen(audience));

    public Task DisplayAdviceScreenAsync(Decision decision) => ShowAsync(() => _userInterface.DisplayAdviceScreen(decision));

    public Task DisplayBankruptcyScreenAsync() => ShowAsync(_userInterface.DisplayBankruptcyScreen);

    public Task DisplayNewsScreenAsync(string headline) =>
        ShowAsync(() => _userInterface.DisplayNewsScreen(headline), effect: "newsflash");

    public Task DisplayMonthScreenAsync(int month) => ShowAsync(() => _userInterface.DisplayMonthScreen(month));

    public async Task<DecisionType> DisplayPresidentialDecisionMainDialogAsync()
    {
        _userInterface.DisplayPresidentialDecisionMainDialog();

        return await _console.WaitForDecisionKeyAsync() switch
        {
            ConsoleKey.D1 => DecisionType.PleaseAGroup,
            ConsoleKey.D2 => DecisionType.PleaseAllGroups,
            ConsoleKey.D3 => DecisionType.ImproveYourChances,
            ConsoleKey.D4 => DecisionType.RaiseSomeCash,
            ConsoleKey.D5 => DecisionType.StrengthenAGroup,
            _ => DecisionType.None
        };
    }

    // Any key other than 1 to 6 gives an option number that does not exist, which takes the player back to the menu.
    public async Task<int> DisplayPresidentialDecisionSubDialogAsync(Decision[] decisions)
    {
        _userInterface.DisplayPresidentialDecisionSubDialog(decisions);
        ConsoleKey key = await _console.WaitForDecisionKeyAsync();

        return key is >= ConsoleKey.D1 and <= ConsoleKey.D6 ? key - ConsoleKey.D0 : 99;
    }

    public Task<DialogResult> DisplayPresidentialDecisionActionDialogAsync(Decision decision) =>
        AskYesNoAsync(() => _userInterface.DisplayPresidentialDecisionActionDialog(decision));

    public Task DisplayDecisionInsufficientFundsScreenAsync(Decision decision, bool isRussianLoanAvailable, bool isAmericanLoanAvailable) =>
        ShowAsync(() => _userInterface.DisplayDecisionInsufficientFundsScreen(decision, isRussianLoanAvailable, isAmericanLoanAvailable));

    public Task DisplayLoanApplicationScreenAsync(LenderCountry country) =>
        ShowAsync(_userInterface.DisplayLoanApplicationScreen, effect: country == LenderCountry.Russia ? "russianAid" : "americanAid");

    public Task DisplayLoanApplicationResultScreenAsync(LoanApplicationResult loanApplicationResult) =>
        ShowAsync(() => _userInterface.DisplayLoanApplicationResultScreen(loanApplicationResult));

    public Task DisplayTransferToSwissBankAccountAsync(SwissBankAccountTransfer swissBankAccountTransfer, Account account) =>
        ShowAsync(() => _userInterface.DisplayTransferToSwissBankAccount(swissBankAccountTransfer, account));

    public Task DisplayAssassinationAttemptAsync(string groupName) =>
        ShowAsync(() => _userInterface.DisplayAssassinationAttempt(groupName));

    public Task DisplayAssassinationFailedScreenAsync() => ShowAsync(_userInterface.DisplayAssassinationFailedScreen);

    public Task DisplayAssassinationSucceededScreenAsync() =>
        ShowAsync(_userInterface.DisplayAssassinationSucceededScreen, effect: "dead");

    public Task DisplayRevolutionScreenAsync() => ShowAsync(_userInterface.DisplayRevolutionScreen, effect: "revolution");

    public Task DisplayRevolutionStartedScreenAsync(RevolutionState revolutionState) =>
        ShowAsync(() => _userInterface.DisplayRevolutionStartedScreen(revolutionState));

    // The console screen reads its keys itself, which cannot be done in the browser, so this one is drawn here.
    public async Task<int> DisplayRevolutionAskForHelpDialogAsync(Revolutionary revolutionary, Dictionary<int, Group> possibleAllies)
    {
        _console.Clear(ConsoleColor.Gray, ConsoleColor.Black);
        _console.WriteCenteredAt(5, $"{revolutionary.RevolutionaryGroupName} have joined with");
        _console.WriteCenteredAt(6, $"{revolutionary.RevolutionaryGroupAllyName}");
        _console.WriteAt(1, 7, $"  Their combined STRENGTH is {revolutionary.CombinedStrength} ");
        _console.WriteAt(1, 9, "  WHO are you ASKING for HELP ? ");

        for (int i = 1; i < 7; i++)
        {
            if (possibleAllies.TryGetValue(i, out Group? value))
            {
                _console.WriteAt(6, 14 + i, $"{i} {value.Name}");
            }
            else
            {
                _console.WriteEmptyLineAt(14 + i);
            }
        }

        while (true)
        {
            ConsoleKey keyPressed = await _console.WaitForDecisionKeyAsync();
            int optionNumber = keyPressed - ConsoleKey.D0;

            if (keyPressed is >= ConsoleKey.D1 and <= ConsoleKey.D6 && possibleAllies.ContainsKey(optionNumber))
            {
                return optionNumber;
            }
        }
    }

    public Task DisplayRevolutionNoAlliesScreenAsync() => ShowAsync(_userInterface.DisplayRevolutionNoAlliesScreen);

    public Task DisplayRevolutionAllyLowPopularityScreenAsync() => ShowAsync(_userInterface.DisplayRevolutionAllyLowPopularityScreen);

    public Task<DialogResult> DisplayRevolutionCrushedDialogAsync() => AskYesNoAsync(() => _userInterface.DisplayRevolutionCrushedDialog());

    public Task DisplayRevolutionOverthrownScreenAsync() => ShowAsync(_userInterface.DisplayRevolutionOverthrownScreen);

    public Task DisplayWarThreatScreenAsync() => ShowAsync(_userInterface.DisplayWarThreatScreen);

    public Task DisplayLeftotoInvadesScreenAsync(WarStats warStats) => ShowAsync(() => _userInterface.DisplayLeftotoInvadesScreen(warStats));

    public Task DisplayWarLostScreenAsync() => ShowAsync(_userInterface.DisplayWarLostScreen);

    public Task DisplayWarWonScreenAsync() => ShowAsync(_userInterface.DisplayWarWonScreen);

    public Task<DialogResult> DisplayEscapeAttemptDialogAsync() => AskYesNoAsync(() => _userInterface.DisplayEscapeAttemptDialog());

    public Task DisplayHelicopterEscapeScreenAsync() => ShowAsync(_userInterface.DisplayHelicopterEscapeScreen);

    public Task DisplayHelicopterWontStartScreenAsync() => ShowAsync(_userInterface.DisplayHelicopterWontStartScreen);

    public Task DisplayEscapeToLeftotoScreenAsync() => ShowAsync(_userInterface.DisplayEscapeToLeftotoScreen);

    public Task DisplayGuerillasCelebratingScreenAsync() => ShowAsync(_userInterface.DisplayGuerillasCelebratingScreen);

    public Task DisplayGuerillasMissedScreenAsync() => ShowAsync(_userInterface.DisplayGuerillasMissedScreen);

    public Task DisplayHelicopterEngineFailureAsync() => ShowAsync(_userInterface.DisplayHelicopterEngineFailure);

    public Task DisplayWarExecutionScreenAsync() => ShowAsync(_userInterface.DisplayWarExecutionScreen);

    // Shows the browser's high score if it is higher, plays the funeral march if the player died, and keeps the best
    // score in the browser for next time.
    public async Task DisplayEndScreenAsync(Score score)
    {
        int storedHighScore = await GetStoredHighScoreAsync();

        if (storedHighScore > score.HighestScore)
        {
            score.HighestScore = storedHighScore;
        }

        await ShowAsync(() => _userInterface.DisplayEndScreen(score),
            effect: score.PointsForStayingAlive == 0 ? "funeral" : null);
        await SaveStoredHighScoreAsync(Math.Max(score.TotalScore, score.HighestScore));
    }

    private async Task ShowAsync(Action display, string? effect = null)
    {
        display();

        if (effect is not null)
        {
            await CallSafeAsync("spectrumDisplay.playEffect", effect);
        }

        await _console.WaitForKeyAsync();
    }

    private async Task<DialogResult> AskYesNoAsync(Action display)
    {
        display();
        return await _console.WaitForDecisionKeyAsync() == ConsoleKey.Y ? DialogResult.Yes : DialogResult.No;
    }

    // Sound and storage are extras: if the browser refuses them, the game carries on without.
    private async Task CallSafeAsync(string function, params object?[] arguments)
    {
        try
        {
            await _js.InvokeVoidAsync(function, arguments);
        }
        catch
        {
            // Ignore audio interop errors
        }
    }

    private async Task<int> GetStoredHighScoreAsync()
    {
        try
        {
            return await _js.InvokeAsync<int>("spectrumDisplay.getHighScore");
        }
        catch
        {
            return 0;
        }
    }

    private Task SaveStoredHighScoreAsync(int score) => CallSafeAsync("spectrumDisplay.setHighScore", score);
}
