using System;
using System.IO;

namespace Dictator.ConsoleInterface;

/// <summary>
///     Keeps the game from drawing into a terminal window that is too small to hold its screen, which would make
///     <see cref="Console.SetCursorPosition(int, int)"/> throw.
/// </summary>
public class TerminalSizeGuard
{
    /// <summary>
    ///     The smallest window width that holds the 32-column screen and the padding to its left.
    /// </summary>
    public const int MinimumWidth = 56;

    /// <summary>
    ///     The smallest window height that holds the 24-row screen.
    /// </summary>
    public const int MinimumHeight = 24;

    private readonly Func<(int Width, int Height)> _readSize;
    private readonly Action<string> _showMessage;
    private readonly Action _pause;

    /// <summary>
    ///     Creates a guard for the real console window.
    /// </summary>
    public TerminalSizeGuard()
        : this(
            () => (Console.WindowWidth, Console.WindowHeight),
            message =>
            {
                Console.Clear();
                Console.Write(message);
            },
            () => System.Threading.Thread.Sleep(250))
    {
    }

    /// <summary>
    ///     Creates a guard with its own way of reading the window size, showing the message and pausing between checks.
    /// </summary>
    /// <param name="readSize">Reads the window's current width and height, in characters.</param>
    /// <param name="showMessage">Shows the message asking the player to enlarge the window.</param>
    /// <param name="pause">Waits before the size is read again.</param>
    public TerminalSizeGuard(Func<(int Width, int Height)> readSize, Action<string> showMessage, Action pause)
    {
        _readSize = readSize;
        _showMessage = showMessage;
        _pause = pause;
    }

    /// <summary>
    ///     Determines whether a window of the given size can hold the game's screen.
    /// </summary>
    public static bool IsLargeEnough(int width, int height)
    {
        return width >= MinimumWidth && height >= MinimumHeight;
    }

    /// <summary>
    ///     Builds the message shown while the window is too small.
    /// </summary>
    public static string BuildMessage(int width, int height)
    {
        return $"Dictator needs a terminal window of at least {MinimumWidth} x {MinimumHeight} characters." +
               Environment.NewLine +
               $"This one is {width} x {height}. Please enlarge it, or press Ctrl+C to quit.";
    }

    /// <summary>
    ///     Returns once the window is large enough, asking the player to enlarge it in the meantime. The message is
    ///     shown again only when the size changes. When the size cannot be read, for example because the output is
    ///     redirected, there is no window to check and it returns at once.
    /// </summary>
    /// <returns><c>true</c> if the player had to enlarge the window; otherwise, <c>false</c>.</returns>
    public bool WaitUntilLargeEnough()
    {
        (int Width, int Height)? shownFor = null;

        while (true)
        {
            (int Width, int Height) size;

            try
            {
                size = _readSize();
            }
            catch (IOException)
            {
                return false;
            }

            if (IsLargeEnough(size.Width, size.Height))
            {
                return shownFor is not null;
            }

            if (shownFor != size)
            {
                _showMessage(BuildMessage(size.Width, size.Height));
                shownFor = size;
            }

            _pause();
        }
    }

    /// <summary>
    ///     Moves the cursor, and if the window has been made too small for the move, waits until the player enlarges it
    ///     and then moves it again. A move that fails while the window is large enough is a genuine error and is not
    ///     retried.
    /// </summary>
    /// <param name="moveCursor">The cursor move, such as a call to <see cref="Console.SetCursorPosition(int, int)"/>.</param>
    /// <param name="afterWaiting">Runs once the window is large enough again, before the move is retried, for example
    /// to clear away the message.</param>
    public void MoveCursor(Action moveCursor, Action? afterWaiting = null)
    {
        try
        {
            moveCursor();
        }
        catch (ArgumentOutOfRangeException) when (WaitUntilLargeEnough())
        {
            afterWaiting?.Invoke();
            moveCursor();
        }
    }
}
