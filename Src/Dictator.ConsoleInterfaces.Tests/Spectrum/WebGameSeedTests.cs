using Dictator.ConsoleInterface;
using Dictator.Core.Services;
using Dictator.Web.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Dictator.ConsoleInterfaces.Tests.Spectrum;

[TestFixture]
public class WebGameSeedTests
{
    [TestCase("https://sfvicente.github.io/Dictator/?seed=42", 42)]
    [TestCase("https://sfvicente.github.io/Dictator/?seed=-7", -7)]
    [TestCase("https://sfvicente.github.io/Dictator/?lang=en&SEED=1934865127", 1934865127)]
    [TestCase("http://localhost:5000/?seed=%2042%20", 42)]
    public void FromUri_WithASeedInTheQuery_UsesIt(string uri, int expected)
    {
        Assert.That(WebGameSeed.FromUri(uri).Value, Is.EqualTo(expected));
    }

    [TestCase("https://sfvicente.github.io/Dictator/")]
    [TestCase("https://sfvicente.github.io/Dictator/?seed=")]
    [TestCase("https://sfvicente.github.io/Dictator/?seed=abc")]
    [TestCase("https://sfvicente.github.io/Dictator/?seed=99999999999")]
    [TestCase("https://sfvicente.github.io/Dictator/?seeds=42")]
    public void FromUri_WithoutAUsableSeed_PicksANewOneEachTime(string uri)
    {
        int[] seeds = new int[5];

        for (int i = 0; i < seeds.Length; i++)
        {
            seeds[i] = WebGameSeed.FromUri(uri).Value;
        }

        Assert.That(seeds, Is.Unique);
    }

    [TestCase("https://sfvicente.github.io/Dictator/", "https://sfvicente.github.io/Dictator/?seed=42")]
    [TestCase("https://sfvicente.github.io/Dictator/?seed=7", "https://sfvicente.github.io/Dictator/?seed=42")]
    [TestCase("http://localhost:5000/?seed=7#top", "http://localhost:5000/?seed=42")]
    public void BuildReplayUri_KeepsThePageAndSetsTheSeed(string uri, string expected)
    {
        Assert.That(WebGameSeed.BuildReplayUri(uri, new GameSeed(42)), Is.EqualTo(expected));
    }

    [Test]
    public void BuildReplayUri_RoundTripsThroughFromUri()
    {
        string replay = WebGameSeed.BuildReplayUri("https://sfvicente.github.io/Dictator/", new GameSeed(-123));

        Assert.That(WebGameSeed.FromUri(replay), Is.EqualTo(new GameSeed(-123)));
    }

    [Test]
    public void AddGameSeed_WithAFactory_SeedsEachGameScopeFromIt()
    {
        var services = new ServiceCollection();
        services.AddDictatorGame()
            .AddGameSeed(_ => WebGameSeed.FromUri("https://sfvicente.github.io/Dictator/?seed=42"));
        services.AddScoped<IConsoleService, WebSpectrumConsoleService>();

        using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using IServiceScope scope = provider.CreateScope();

        Assert.That(scope.ServiceProvider.GetRequiredService<GameSeed>(), Is.EqualTo(new GameSeed(42)));
        IRandomService randomService = scope.ServiceProvider.GetRequiredService<IRandomService>();
        var expected = new RandomService(42);
        for (int i = 0; i < 10; i++)
        {
            Assert.That(randomService.Next(1000), Is.EqualTo(expected.Next(1000)));
        }
    }
}
