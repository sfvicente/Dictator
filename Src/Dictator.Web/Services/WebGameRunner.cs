using Dictator.ConsoleInterface;
using Dictator.Core;
using Microsoft.JSInterop;

namespace Dictator.Web.Services;

/// <summary>
///     The web edition's game: plays <see cref="GameLoop"/> through the browser screens, one game after another, until
///     the page closes.
/// </summary>
public class WebGameRunner
{
    private readonly WebGameScreens _screens;
    private readonly GameLoop _gameLoop;

    public WebGameRunner(
        IEngine engine,
        IUserInterface userInterface,
        WebSpectrumConsoleService console,
        IJSRuntime js)
    {
        _screens = new WebGameScreens(userInterface, console, js);
        _gameLoop = new GameLoop(engine, _screens);
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        _screens.Initialise();

        while (!cancellationToken.IsCancellationRequested)
        {
            await PlaySingleGameAsync(cancellationToken);
        }
    }

    public Task PlaySingleGameAsync(CancellationToken cancellationToken = default) =>
        _gameLoop.PlaySingleGameAsync(cancellationToken);
}
