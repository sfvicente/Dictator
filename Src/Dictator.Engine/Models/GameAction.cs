namespace Dictator.Core.Models;

/// <summary>
///     Represents an action that is performed during an instance of a game that might affect individual
///     groups and treasury.
/// </summary>
public abstract class GameAction
{
    public int Cost { get; set; }
    public int MonthlyCost { get; set; }
    public string GroupPopularityChanges { get; set; } = string.Empty;
    public string GroupStrengthChanges { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool HasBeenUsed { get; set; }
}
