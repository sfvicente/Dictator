using Dictator.Core.Services;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class RandomServiceTests
{
    private RandomService _randomService = null!;

    [SetUp]
    public void Setup()
    {
        _randomService = new RandomService();
    }

    [Test]
    public void Next_MaxValue_ReturnsValueLessThanMax()
    {
        int maxValue = 100;
        int result = _randomService.Next(maxValue);
        Assert.That(result, Is.LessThan(maxValue));
    }

    [Test]
    public void Next_MinMaxValues_ReturnsValueInRange()
    {
        int minValue = 50;
        int maxValue = 100;
        int result = _randomService.Next(minValue, maxValue);
        Assert.That(result, Is.GreaterThanOrEqualTo(minValue));
        Assert.That(result, Is.LessThan(maxValue));
    }

    private static int[] Draw(RandomService randomService)
    {
        int[] values = new int[20];

        for (int i = 0; i < values.Length; i += 2)
        {
            values[i] = randomService.Next(1000);
            values[i + 1] = randomService.Next(-50, 50);
        }

        return values;
    }

    [Test]
    public void Constructor_WithTheSameSeed_ProducesTheSameSequence()
    {
        int[] first = Draw(new RandomService(42));
        int[] second = Draw(new RandomService(42));

        Assert.That(second, Is.EqualTo(first));
    }

    [Test]
    public void Constructor_WithDifferentSeeds_ProducesDifferentSequences()
    {
        Assert.That(Draw(new RandomService(42)), Is.Not.EqualTo(Draw(new RandomService(43))));
    }
}