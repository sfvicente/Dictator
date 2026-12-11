using System;
using System.IO;
using Dictator.ConsoleInterface;
using Dictator.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Dictator;

class Program
{
    static int Main(string[] args)
    {
        IHost builtHost;

        try
        {
            builtHost = CreateHostBuilder(args).Build();
        }
        catch (FormatException ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 2;
        }

        using IHost host = builtHost;
        using IServiceScope scope = host.Services.CreateScope();
        GameSeed seed = scope.ServiceProvider.GetRequiredService<GameSeed>();
        Game game = scope.ServiceProvider.GetRequiredService<Game>();

        ShowSeedInWindowTitle(seed);
        game.Start();

        return 0;
    }

    /// <summary>
    ///     Creates a new instance of the host builder with all the required services added to the container.
    /// </summary>
    /// <param name="args">The command line arguments, which may include <c>--seed &lt;number&gt;</c>.</param>
    /// <returns>The initialized <see cref="IHostBuilder"/>.</returns>
    static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args).ConfigureServices((context, services) => services
            .AddDictatorGame()
            .AddGameSeed(GameSeed.Resolve(context.Configuration[GameSeed.OptionName]))
            .AddSingleton<IHighScoreStore>(_ => new FileHighScoreStore())
            .AddScoped<IConsoleService, ConsoleService>()
        );

    /// <summary>
    ///     Shows the seed in the terminal window's title, where it stays visible during the game, so that the game can
    ///     be replayed with <c>--seed</c>.
    /// </summary>
    static void ShowSeedInWindowTitle(GameSeed seed)
    {
        try
        {
            Console.Title = $"Dictator (seed {seed.Value})";
        }
        catch (Exception ex) when (ex is IOException or PlatformNotSupportedException)
        {
            // Some terminals have no title to set; the game does not need it.
        }
    }
}
