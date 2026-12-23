using System;
using System.Globalization;

namespace Dictator.ConsoleInterface;

/// <summary>
///     The seed of the game's random numbers. Two games with the same seed, answered with the same keys, play out the
///     same way, which makes a game, or a bug found in one, reproducible.
/// </summary>
/// <param name="Value">The seed.</param>
public sealed record GameSeed(int Value)
{
    /// <summary>
    ///     The name of the command-line option that sets the seed, as in <c>--seed 42</c> or <c>--seed=42</c>.
    /// </summary>
    public const string OptionName = "seed";

    /// <summary>
    ///     Reads the seed given on the command line, or picks a new one when none was given.
    /// </summary>
    /// <param name="optionValue">The value of the <c>--seed</c> option, or <c>null</c> if it was not given.</param>
    /// <returns>The seed to play with.</returns>
    /// <exception cref="FormatException">The value is not a whole number that fits in an <see cref="int"/>.</exception>
    public static GameSeed Resolve(string? optionValue)
    {
        if (optionValue is null)
        {
            return new GameSeed(Random.Shared.Next());
        }

        if (int.TryParse(optionValue.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int seed))
        {
            return new GameSeed(seed);
        }

        throw new FormatException(
            $"The --{OptionName} option needs a whole number from {int.MinValue} to {int.MaxValue}, " +
            $"but was given \"{optionValue}\".");
    }
}
