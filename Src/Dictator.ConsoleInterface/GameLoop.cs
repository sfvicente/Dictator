using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Dictator.ConsoleInterface.Common;
using Dictator.Core;
using Dictator.Core.Models;

namespace Dictator.ConsoleInterface;

/// <summary>
///     The rules of a game from start to finish: which events happen each month, in which order, and what the player's
///     answers lead to. Both editions play through this one loop; they differ only in their <see cref="IGameScreens"/>.
/// </summary>
public class GameLoop
{
    private readonly IEngine _engine;
    private readonly IGameScreens _screens;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GameLoop"/> class.
    /// </summary>
    /// <param name="engine">The engine component responsible for the coordination of business calls to the services.</param>
    /// <param name="screens">The screens that show the game and ask the player's questions.</param>
    public GameLoop(IEngine engine, IGameScreens screens)
    {
        _engine = engine;
        _screens = screens;
    }

    /// <summary>
    ///     Plays one game, from engine initialisation until the game is over.
    /// </summary>
    /// <param name="cancellationToken">Stops the game at the start of the next month, for example when the web page closes.</param>
    public async Task PlaySingleGameAsync(CancellationToken cancellationToken = default)
    {
        _engine.Initialise();
        await _screens.DisplayIntroScreenAsync();
        await _screens.DisplayTitleScreenAsync();
        await _screens.DisplayWelcomeScreenAsync(_engine.GetHighScore());
        await DisplayAccountDetailsAsync();
        await DisplayPoliceReportScreenAsync();

        while (!cancellationToken.IsCancellationRequested)
        {
            _engine.SetMonthlyMinimalPopularityAndStrength();
            _engine.SetMonthlyRevolutionStrength();
            await AdvanceAndDisplayCurrentMonthAsync();
            _engine.Plot();
            await ProcessTreasuryMonthlyCostsAsync();
            await TriggerAndHandleAudienceRequestAsync();
            _engine.Plot();

            if (await TryProcessAssassinationAttemptAsync() || await TryProcessConflictAsync())
            {
                await ProcessEndAsync();
                break;
            }

            _engine.Plot();
            await ProcessPoliceReportAsync();
            await HandlePresidentialDecisionAsync();
            await ProcessPoliceReportAsync();

            if (_engine.ShouldNewsHappen())
            {
                await ExecuteRandomNewsflashAsync();
                _engine.Plot();
                await ProcessPoliceReportAsync();
            }

            if (_engine.TryTriggerRevoltGroup())
            {
                if (await TryProcessGovernmentOverthrownAsync())
                {
                    await ProcessEndAsync();
                    break;
                }
            }
        }
    }

    /// <summary>
    ///     Advances the current month and displays it on the month screen.
    /// </summary>
    private async Task AdvanceAndDisplayCurrentMonthAsync()
    {
        _engine.AdvanceMonth();
        await _screens.DisplayMonthScreenAsync(_engine.GetMonth());
    }

    /// <summary>
    ///     Handles the payment of the monthly costs and the check for bankruptcy.
    /// </summary>
    private async Task ProcessTreasuryMonthlyCostsAsync()
    {
        _engine.PayMonthlyCosts();

        if (_engine.IsGovernmentBankrupt())
        {
            await _screens.DisplayBankruptcyScreenAsync();
            _engine.ApplyBankruptcyEffects();
            _engine.Plot();  // Recalculate the probability of the assassination and revolution events
            await ProcessPoliceReportAsync();
        }
    }

    /// <summary>
    ///     Displays the account details screen.
    /// </summary>
    private Task DisplayAccountDetailsAsync() => _screens.DisplayAccountScreenAsync(_engine.GetAccount());

    /// <summary>
    ///     Displays the police report screen.
    /// </summary>
    private Task DisplayPoliceReportScreenAsync() => _screens.DisplayPoliceReportScreenAsync(_engine.GetPoliceReport());

    /// <summary>
    ///     Generates and processes an audience request from one of the groups.
    /// </summary>
    private async Task TriggerAndHandleAudienceRequestAsync()
    {
        Audience audience = _engine.SelectRandomUnusedAudienceRequest();

        await _screens.DisplayAudienceScreenAsync(audience);

        if (await DoesPlayerAcceptAdviceAsync())
        {
            await _screens.DisplayAdviceScreenAsync(audience);
        }

        await AskForAudienceDecisionAsync(audience);
        await DisplayAccountDetailsAsync();
    }

    /// <summary>
    ///     Determines if the player has chosen to accept advice.
    /// </summary>
    /// <returns><c>true</c> if the player accepted advice; otherwise, <c>false</c>.</returns>
    private async Task<bool> DoesPlayerAcceptAdviceAsync() =>
        await _screens.DisplayAdviceRequestDialogAsync() == DialogResult.Yes;

    /// <summary>
    ///     Asks the player to make a decision on a request made by one of the groups. The player can either accept or
    ///     refuse the request.
    /// </summary>
    /// <param name="audience">The audience that the player will be asked to make a decision on.</param>
    private async Task AskForAudienceDecisionAsync(Audience audience)
    {
        if (!_engine.CanAfford(audience))
        {
            await _screens.DisplayAudienceInsufficientFundsScreenAsync();
            _engine.RefuseAudienceRequest(audience);
            return;
        }

        if (await _screens.DisplayAudienceDecisionDialogAsync(audience) == DialogResult.Yes)
        {
            _engine.AcceptAudienceRequest(audience);
        }
        else
        {
            _engine.RefuseAudienceRequest(audience);
        }
    }

    /// <summary>
    ///     Asks the player if the police report should be displayed and if the player accepts, displays it.
    /// </summary>
    private async Task ProcessPoliceReportAsync()
    {
        PoliceReportRequest policeReportRequest = _engine.RequestPoliceReport();

        if (await _screens.DisplayPoliceReportRequestDialogAsync(policeReportRequest) == DialogResult.Yes)
        {
            _engine.PayFromTreasury(1);
            await DisplayPoliceReportScreenAsync();
        }
    }

    /// <summary>
    ///     Tries to process an assassination attempt, determining if it should happen and then if it is successful.
    /// </summary>
    /// <returns><c>true</c> if an assassination is processed and successful that leads to the end of the current game; otherwise, <c>false</c>.</returns>
    private async Task<bool> TryProcessAssassinationAttemptAsync()
    {
        var (shouldHappen, assassinGroupType) = _engine.ShouldAssassinationAttemptHappen();

        if (shouldHappen && assassinGroupType.HasValue)
        {
            await _screens.DisplayAssassinationAttemptAsync(_engine.GetAssassinationGroupName(assassinGroupType.Value));

            if (_engine.IsAssassinationSuccessful())
            {
                await _screens.DisplayAssassinationSucceededScreenAsync();
                _engine.KillPlayer();
                return true;
            }

            await _screens.DisplayAssassinationFailedScreenAsync();
        }

        // Either no attempt happened or the attempt failed, so the game goes on
        return false;
    }

    /// <summary>
    ///     Tries to process a conflict, determining if it exists and if it leads to war.
    /// </summary>
    /// <returns><c>true</c> if a conflict is processed that leads to the end of the current game; otherwise, <c>false</c>.</returns>
    private async Task<bool> TryProcessConflictAsync()
    {
        if (!_engine.DoesConflictExist())
        {
            return false;
        }

        if (!_engine.ShouldWarHappen())
        {
            await _screens.DisplayWarThreatScreenAsync();
            _engine.ApplyThreatOfWarEffects();
            return false;
        }

        WarStats warStats = _engine.BeginInvasion();

        await _screens.DisplayLeftotoInvadesScreenAsync(warStats);

        if (_engine.ExecuteWar(warStats))
        {
            await _screens.DisplayWarWonScreenAsync();
            _engine.SetGroupStrength(GroupType.Leftotans, 0);
            return false;
        }

        await ProcessWarLostScenarioAsync();
        return true;
    }

    /// <summary>
    ///     Processes the scenario when the player loses the war.
    /// </summary>
    private async Task ProcessWarLostScenarioAsync()
    {
        await _screens.DisplayWarLostScreenAsync();

        if (_engine.HasPlayerPurchasedHelicopter())
        {
            if (_engine.IsPlayerAbleToEscapeAfterLosingWar())
            {
                await _screens.DisplayHelicopterEscapeScreenAsync();
            }
            else
            {
                await _screens.DisplayHelicopterEngineFailureAsync();
                _engine.KillPlayer();
            }
        }
        else
        {
            await _screens.DisplayWarExecutionScreenAsync();
            _engine.KillPlayer();
        }
    }

    /// <summary>
    ///     Handles the menu and sub menu selection of the presidential decision until one is executed or the player leaves.
    /// </summary>
    private async Task HandlePresidentialDecisionAsync()
    {
        while (true)
        {
            DecisionType decisionType = await _screens.DisplayPresidentialDecisionMainDialogAsync();

            if (decisionType == DecisionType.None)
            {
                return;
            }

            Decision[] decisions = _engine.GetDecisionsByType(decisionType);
            int optionSelected = await _screens.DisplayPresidentialDecisionSubDialogAsync(decisions);

            if (_engine.DoesPresidentialOptionExistAndIsAvailable(decisionType, optionSelected) &&
                await TryProcessSelectedDecisionAsync(_engine.GetDecisionByTypeAndIndex(decisionType, optionSelected)))
            {
                return;
            }
        }
    }

    /// <summary>
    ///     Attempts to process the selected presidential decision, taking into account the non-standard decisions such as
    ///     loans, a bigger bodyguard and the transfer to the Swiss bank account.
    /// </summary>
    /// <param name="decision">The decision the player selected.</param>
    /// <returns><c>true</c> if the decision has been executed; otherwise, <c>false</c>.</returns>
    private async Task<bool> TryProcessSelectedDecisionAsync(Decision decision)
    {
        switch (decision.DecisionSubType)
        {
            case DecisionSubType.TransferToSwissAccount:
                SwissBankAccountTransfer transfer = _engine.TransferToSwissBankAccount();
                await _screens.DisplayTransferToSwissBankAccountAsync(transfer, _engine.GetAccount());
                return true;
            case DecisionSubType.AskForAmericanLoan:
                await AskForLoanAsync(LenderCountry.America);
                return true;
            case DecisionSubType.AskForRussianLoan:
                await AskForLoanAsync(LenderCountry.Russia);
                return true;
        }

        if (await DoesPlayerAcceptAdviceAsync())
        {
            await _screens.DisplayAdviceScreenAsync(decision);
        }

        if (!_engine.CanAfford(decision))
        {
            bool russianLoanAvailable = !_engine.HasLoanBeenGranted(LenderCountry.Russia);
            bool americanLoanAvailable = !_engine.HasLoanBeenGranted(LenderCountry.America);
            await _screens.DisplayDecisionInsufficientFundsScreenAsync(decision, russianLoanAvailable, americanLoanAvailable);
            return false;
        }

        if (await _screens.DisplayPresidentialDecisionActionDialogAsync(decision) != DialogResult.Yes)
        {
            return false;
        }

        if (decision.DecisionSubType == DecisionSubType.IncreaseBodyGuard)
        {
            _engine.IncreaseBodyguard();
        }
        else
        {
            if (decision.DecisionSubType == DecisionSubType.PurchaseHelicopter)
            {
                _engine.PurchaseHelicopter();
            }

            _engine.MarkDecisionAsUsed(decision.Text);
        }

        _engine.ApplyDecisionEffects(decision);
        return true;
    }

    /// <summary>
    ///     Requests a loan from a foreign country.
    /// </summary>
    /// <param name="country">The country the request is made to.</param>
    private async Task AskForLoanAsync(LenderCountry country)
    {
        await _screens.DisplayLoanApplicationScreenAsync(country);
        await _screens.DisplayLoanApplicationResultScreenAsync(_engine.AskForLoan(country));
    }

    /// <summary>
    ///     Executes a random unused newsflash.
    /// </summary>
    private async Task ExecuteRandomNewsflashAsync()
    {
        News unusedRandomNews = _engine.SelectRandomUnusedNews();

        await _screens.DisplayNewsScreenAsync(unusedRandomNews.Text);
        _engine.ApplyNewsEffects(unusedRandomNews);
    }

    /// <summary>
    ///     Starts the revolution, which may overthrow the government.
    /// </summary>
    /// <returns><c>true</c> if the game ends: the player escaped, or the revolution succeeded; otherwise, <c>false</c>.</returns>
    private async Task<bool> TryProcessGovernmentOverthrownAsync()
    {
        await _screens.DisplayRevolutionScreenAsync();

        if (await _screens.DisplayEscapeAttemptDialogAsync() == DialogResult.Yes)
        {
            await AttemptEscapeAsync();
            return true;
        }

        Dictionary<int, Group> possibleAllies = _engine.FindPossibleAlliesForPlayer();

        if (possibleAllies.Count > 0)
        {
            Revolutionary revolutionary = _engine.GetRevolutionary();
            int selectedAllyGroupId = await _screens.DisplayRevolutionAskForHelpDialogAsync(revolutionary, possibleAllies);

            if (_engine.DoesGroupAcceptAllianceInRevolution(selectedAllyGroupId))
            {
                _engine.SetPlayerAllyForRevolution(selectedAllyGroupId);
            }
            else
            {
                await _screens.DisplayRevolutionAllyLowPopularityScreenAsync();
            }
        }
        else
        {
            await _screens.DisplayRevolutionNoAlliesScreenAsync();
        }

        await _screens.DisplayRevolutionStartedScreenAsync(_engine.GetRevolutionState());

        if (_engine.DoesRevolutionSucceed())
        {
            await _screens.DisplayRevolutionOverthrownScreenAsync();
            _engine.KillPlayer();
            return true;
        }

        if (await _screens.DisplayRevolutionCrushedDialogAsync() == DialogResult.Yes)
        {
            _engine.PunishRevolutionaries();
        }

        _engine.ApplyRevolutionCrushedEffects();
        return false;
    }

    /// <summary>
    ///     Attempts an escape from a revolution, by helicopter if the player bought one, otherwise to Leftoto.
    /// </summary>
    private async Task AttemptEscapeAsync()
    {
        if (!_engine.HasPlayerPurchasedHelicopter())
        {
            await EscapeToLeftotoAsync();
        }
        else if (_engine.IsPlayerAbleToEscapeByHelicopter())
        {
            await _screens.DisplayHelicopterEscapeScreenAsync();
        }
        else
        {
            await _screens.DisplayHelicopterWontStartScreenAsync();
            await EscapeToLeftotoAsync();
        }
    }

    /// <summary>
    ///     Handles the escape of the player to Leftoto and the encounter with the guerrillas.
    /// </summary>
    private async Task EscapeToLeftotoAsync()
    {
        await _screens.DisplayEscapeToLeftotoScreenAsync();

        if (_engine.DoesGuerrillaCatchPlayerEscaping())
        {
            await _screens.DisplayGuerillasCelebratingScreenAsync();
            _engine.KillPlayer();
        }
        else
        {
            await _screens.DisplayGuerillasMissedScreenAsync();
        }
    }

    /// <summary>
    ///     Processes the end of the current game: shows the final score, saves the high score if beaten and shows the
    ///     final police report.
    /// </summary>
    private async Task ProcessEndAsync()
    {
        await _screens.DisplayEndScreenAsync(_engine.GetCurrentScore());
        _engine.SaveHighScore();
        await _screens.DisplayFinalPoliceReportScreenAsync(_engine.GetPoliceReport());
    }
}
