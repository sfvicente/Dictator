using Dictator.Core;

namespace Dictator.ConsoleInterface;

/// <summary>
///     The console edition's game: plays <see cref="GameLoop"/> through the console screens, one game after another.
/// </summary>
public class Game
{
    private readonly IUserInterface _userInterface;
    private readonly GameLoop _gameLoop;

    /// <summary>
    ///     Initializes a new instance of the <see cref="Game"/> class from an <see cref="IEngine"/> and a <see cref="IUserInterface"/> components.
    /// </summary>
    /// <param name="engine">The engine component responsible for the coordination of business calls to the services.</param>
    /// <param name="userInterface">The user interface component responsible for displaying the screens.</param>
    public Game(IEngine engine, IUserInterface userInterface)
    {
        _userInterface = userInterface;
        _gameLoop = new GameLoop(engine, new ConsoleGameScreens(userInterface));
    }

    /// <summary>
    ///     Starts a game cycle which initialises the interface and processes the game flow.
    /// </summary>
    public void Start()
    {
        _userInterface.Initialise();

        while (true)
        {
            PlaySingleGame();
        }
    }

    /// <summary>
    ///     Executes a single playthrough from engine initialisation until game over.
    /// </summary>
    public void PlaySingleGame()
    {
        // The console screens wait for keys themselves, so every step has already finished when it returns: waiting
        // here never blocks on anything still in progress.
        _gameLoop.PlaySingleGameAsync().GetAwaiter().GetResult();
    }
}
