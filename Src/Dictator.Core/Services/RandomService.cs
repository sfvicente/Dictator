using System;

namespace Dictator.Core.Services;

public interface IRandomService
{
    int Next(int maxValue);
    int Next(int minValue, int maxValue);
}

public class RandomService : IRandomService
{
    private readonly Random _random;

    /// <summary>
    ///     Creates a random service with an unpredictable sequence.
    /// </summary>
    public RandomService()
    {
        _random = new Random();
    }

    /// <summary>
    ///     Creates a random service whose sequence is fixed by a seed, so a game played with the same seed and the same
    ///     key presses plays out the same way.
    /// </summary>
    /// <param name="seed">The seed of the sequence.</param>
    public RandomService(int seed)
    {
        _random = new Random(seed);
    }

    public int Next(int maxValue)
    {
        return _random.Next(maxValue);
    }

    public int Next(int minValue, int maxValue)
    {
        return _random.Next(minValue, maxValue);
    }
}