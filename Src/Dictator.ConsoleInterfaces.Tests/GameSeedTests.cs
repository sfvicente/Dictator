using System;
using Dictator.ConsoleInterface;
using Dictator.Core.Services;
using Dictator.Web.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Dictator.ConsoleInterfaces.Tests;

[TestFixture]
public class GameSeedTests
{
    [TestCase("42", 42)]
    [TestCase("0", 0)]
    [TestCase("-7", -7)]
    [TestCase(" 123 ", 123)]
    [TestCase("2147483647", int.MaxValue)]
    [TestCase("-2147483648", int.MinValue)]
    public void Resolve_WithAWholeNumber_UsesIt(string optionValue, int expected)
    {
        Assert.That(GameSeed.Resolve(optionValue).Value, Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("4.2")]
    [TestCase("1,000")]
    [TestCase("2147483648")]
    public void Resolve_WithAValueThatIsNotAWholeNumber_ThrowsAFormatExceptionNamingTheOption(string optionValue)
    {
        FormatException ex = Assert.Throws<FormatException>(() => GameSeed.Resolve(optionValue))!;

        Assert.That(ex.Message, Does.Contain("--seed"));
        Assert.That(ex.Message, Does.Contain($"\"{optionValue}\""));
    }

    [Test]
    public void Resolve_WithoutTheOption_PicksANewSeedEachTime()
    {
        int[] seeds = new int[5];

        for (int i = 0; i < seeds.Length; i++)
        {
            seeds[i] = GameSeed.Resolve(null!).Value;
        }

        Assert.That(seeds, Is.Unique);
    }

    private static int[] DrawFromNewScope(ServiceProvider provider)
    {
        using IServiceScope scope = provider.CreateScope();
        IRandomService randomService = scope.ServiceProvider.GetRequiredService<IRandomService>();
        int[] values = new int[10];

        for (int i = 0; i < values.Length; i++)
        {
            values[i] = randomService.Next(1000);
        }

        return values;
    }

    [Test]
    public void AddGameSeed_MakesEveryGameScopeDrawTheSeedsSequence()
    {
        var services = new ServiceCollection();
        services.AddDictatorGame().AddGameSeed(new GameSeed(42));
        services.AddScoped<IConsoleService, WebSpectrumConsoleService>();

        using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        Assert.That(provider.GetRequiredService<GameSeed>(), Is.EqualTo(new GameSeed(42)));
        int[] firstGame = DrawFromNewScope(provider);
        int[] secondGame = DrawFromNewScope(provider);
        Assert.That(secondGame, Is.EqualTo(firstGame), "Every game scope should start the sequence afresh.");

        var expected = new RandomService(42);
        int[] drawn = firstGame;
        for (int i = 0; i < drawn.Length; i++)
        {
            Assert.That(drawn[i], Is.EqualTo(expected.Next(1000)), $"Value {i} should follow seed 42.");
        }
    }
}
