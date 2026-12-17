using Microsoft.AspNetCore.Components.Web;

namespace Dictator.Web.Services;

/// <summary>
///     Decides which browser key presses count as game keys.
/// </summary>
public static class WebKeyboard
{
    /// <summary>
    ///     Keys without a printable character that still count as "any key". Everything else with a name, such as
    ///     <c>Shift</c>, <c>Tab</c>, <c>F11</c> or <c>AudioVolumeUp</c>, belongs to the browser or the system.
    /// </summary>
    private static readonly HashSet<string> NamedGameKeys =
    [
        "Enter", "Escape", "Backspace", "Delete", "Insert", "Home", "End", "PageUp", "PageDown",
        "ArrowUp", "ArrowDown", "ArrowLeft", "ArrowRight"
    ];

    /// <summary>
    ///     Tells whether a key press activates a focused button, as Enter and Space do. Such a press is the button's,
    ///     and must not also reach the game as a key of its own.
    /// </summary>
    /// <param name="e">The browser's key press.</param>
    /// <returns><c>true</c> for Enter and Space.</returns>
    public static bool PressesButton(KeyboardEventArgs e) => e.Key is "Enter" or " ";

    /// <summary>
    ///     Gets the game key for a key press in the browser.
    /// </summary>
    /// <param name="e">The browser's key press.</param>
    /// <returns>
    ///     The game key, with <see cref="ConsoleKey.Spacebar"/> standing for any key the game has no special use for, or
    ///     <c>null</c> when the press is not meant for the game: a browser shortcut such as Ctrl+C, or a held-down key
    ///     repeating, which would otherwise run through the following screens and questions.
    /// </returns>
    public static ConsoleKey? ToGameKey(KeyboardEventArgs e)
    {
        if (e.Repeat || e.CtrlKey || e.AltKey || e.MetaKey)
        {
            return null;
        }

        // The browser reports a printable key as its character, and any other key by name.
        bool isPrintable = e.Key?.Length == 1;

        if (!isPrintable && !NamedGameKeys.Contains(e.Key ?? string.Empty))
        {
            return null;
        }

        return e.Key!.ToUpperInvariant() switch
        {
            "Y" => ConsoleKey.Y,
            "N" => ConsoleKey.N,
            "1" => ConsoleKey.D1,
            "2" => ConsoleKey.D2,
            "3" => ConsoleKey.D3,
            "4" => ConsoleKey.D4,
            "5" => ConsoleKey.D5,
            "6" => ConsoleKey.D6,
            "7" => ConsoleKey.D7,
            "8" => ConsoleKey.D8,
            "9" => ConsoleKey.D9,
            "0" => ConsoleKey.D0,
            "ENTER" => ConsoleKey.Enter,
            _ => ConsoleKey.Spacebar
        };
    }
}
