using System;
using System.Linq;
using Dictator.Core.Models;

namespace Dictator.Core.Services;

public interface IDecisionService
{
    public Decision[] GetDecisionsByType(DecisionType decisionType);
    public Decision GetDecisionByTypeAndIndex(DecisionType decisionType, int optionNumber);
    public bool DoesPresidentialOptionExistAndIsAvailable(DecisionType decisionType, int optionNumber);
    public void MarkDecisionAsUsed(string text);
    void ApplyDecisionEffects(Decision decision);
}

public class DecisionService : IDecisionService
{
    private readonly IGameState _gameState;
    private readonly IAccountService _accountService;
    private readonly IGroupService _groupService;

    public DecisionService(
        IGameState gameState,
        IAccountService accountService,
        IGroupService groupService)
    {
        _gameState = gameState;
        _accountService = accountService;
        _groupService = groupService;
    }

    /// <summary>
    ///     Retrieves all the decisions of a specific type.
    /// </summary>
    /// <param name="decisionType">The type of decision.</param>
    /// <returns>An array of decisions of the specified type.</returns>
    public Decision[] GetDecisionsByType(DecisionType decisionType)
    {
        Decision[] decisions = _gameState.GetDecisions();
        return decisions.Where(x => x.Type == decisionType).ToArray();
    }

    /// <summary>
    ///     Retrieves a decisions with the specified type and index.
    /// </summary>
    /// <param name="decisionType">The type of decision.</param>
    /// <param name="optionNumber">The position of the decision within the group of decisions with the specified type.</param>
    /// <returns>The position that matches the specified type and at the specific position.</returns>
    public Decision GetDecisionByTypeAndIndex(DecisionType decisionType, int optionNumber)
    {
        // Options are numbered from 1, as shown on the menu.
        ArgumentOutOfRangeException.ThrowIfLessThan(optionNumber, 1);

        Decision[] filteredDecisions = GetDecisionsByType(decisionType);

        ArgumentOutOfRangeException.ThrowIfGreaterThan(optionNumber, filteredDecisions.Length);

        return filteredDecisions[optionNumber - 1];
    }

    /// <summary>
    ///     Determines if a presidential option exists and is available for selection.
    /// </summary>
    /// <param name="decisionType">The type of decision.</param>
    /// <param name="optionNumber">The option number within the type group of the decision.</param>
    /// <returns><c>true</c> if the presidential decision exists and is available for selection; otherwise, <c>false</c>.</returns>
    public bool DoesPresidentialOptionExistAndIsAvailable(DecisionType decisionType, int optionNumber)
    {
        Decision[] filteredDecisions = GetDecisionsByType(decisionType);

        // Options are numbered from 1, as shown on the menu; anything outside the list does not exist.
        if (optionNumber < 1 || optionNumber > filteredDecisions.Length)
        {
            return false;
        }

        if (filteredDecisions[optionNumber - 1].HasBeenUsed)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    ///     Marks a presidential decision option as used.
    /// </summary>
    /// <param name="text">The text of the presidential decision which will be marked as used.</param>
    public void MarkDecisionAsUsed(string text)
    {
        Decision[] decisions = _gameState.GetDecisions();
        Decision item = decisions.Where(x => x.Text == text).Single();

        item.HasBeenUsed = true;
    }

    /// <summary>
    ///     Applies the effects of a decision on the groups popularity and strength with the costs of treasury.
    /// </summary>
    /// <param name="decision">The decision whose effects will be apply.</param>
    public void ApplyDecisionEffects(Decision decision)
    {
        ArgumentNullException.ThrowIfNull(decision);

        _groupService.ApplyPopularityChange(decision.GroupPopularityChanges);
        _groupService.ApplyStrengthChange(decision.GroupStrengthChanges);
        _accountService.ApplyTreasuryChanges(decision.Cost, decision.MonthlyCost);
    }
}
