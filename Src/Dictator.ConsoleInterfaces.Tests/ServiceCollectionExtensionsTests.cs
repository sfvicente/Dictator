using Dictator.ConsoleInterface;
using Dictator.Core;
using Dictator.Core.Models;
using Dictator.Core.Services;
using Dictator.Web.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Dictator.ConsoleInterfaces.Tests;

[TestFixture]
public class ServiceCollectionExtensionsTests
{
    [Test]
    public void AddDictatorGame_WithStrictContainerValidation_ResolvesGameEngineAndUserInterfaceWithinScope()
    {
        var services = new ServiceCollection();
        services.AddDictatorGame();
        services.AddScoped<IConsoleService, WebSpectrumConsoleService>();

        using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        using IServiceScope scope = provider.CreateScope();
        Game game = scope.ServiceProvider.GetRequiredService<Game>();
        IEngine engine = scope.ServiceProvider.GetRequiredService<IEngine>();
        IUserInterface userInterface = scope.ServiceProvider.GetRequiredService<IUserInterface>();

        Assert.That(game, Is.Not.Null);
        Assert.That(engine, Is.Not.Null);
        Assert.That(userInterface, Is.Not.Null);
    }

    [Test]
    public void AddDictatorGame_ResolvingGameFromRootProviderWithScopeValidation_ThrowsInvalidOperationException()
    {
        var services = new ServiceCollection();
        services.AddDictatorGame();
        services.AddScoped<IConsoleService, WebSpectrumConsoleService>();

        using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<Game>());
    }

    [Test]
    public void AddDictatorGame_AcrossSeparateScopes_IsolatesGameStateAndModelsPerScope()
    {
        var services = new ServiceCollection();
        services.AddDictatorGame();
        services.AddScoped<IConsoleService, WebSpectrumConsoleService>();

        using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        using IServiceScope scope1 = provider.CreateScope();
        using IServiceScope scope2 = provider.CreateScope();

        IGameState state1 = scope1.ServiceProvider.GetRequiredService<IGameState>();
        IGameState state2 = scope2.ServiceProvider.GetRequiredService<IGameState>();
        IGovernment gov1 = scope1.ServiceProvider.GetRequiredService<IGovernment>();
        IRevolution rev1 = scope1.ServiceProvider.GetRequiredService<IRevolution>();

        Assert.That(state1, Is.Not.SameAs(state2));
        Assert.That(gov1, Is.SameAs(state1.GetGovernment()));
        Assert.That(rev1, Is.SameAs(state1.GetRevolution()));
    }

    [Test]
    public void AddDictatorGame_WithConsoleFileHighScoreStoreOverride_ResolvesCleanlyUnderStrictValidation()
    {
        var services = new ServiceCollection();
        services.AddDictatorGame();
        services.AddSingleton<IHighScoreStore>(_ => new FileHighScoreStore());
        services.AddScoped<IConsoleService, ConsoleService>();

        using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        using IServiceScope scope = provider.CreateScope();
        IHighScoreStore store = scope.ServiceProvider.GetRequiredService<IHighScoreStore>();
        Game game = scope.ServiceProvider.GetRequiredService<Game>();

        Assert.That(store, Is.TypeOf<FileHighScoreStore>());
        Assert.That(game, Is.Not.Null);
    }
}
