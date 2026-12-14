using System;

namespace Dictator.ConsoleInterface;

public interface IConsoleService
{
    void Initialise();
    void Write(string text, ConsoleColor foregroundColor);
    void Write(string text, ConsoleColor backgroundColor, ConsoleColor foregroundColor);
    void WriteEmptyLineAt(int top);
    void WriteEmptyLineAt(int top, ConsoleColor backgroundColor);
    void WriteAt(int left, int top, string text, ConsoleColor backgroundColor, ConsoleColor foregroundColor);
    void WriteAt(int left, int top, string text, ConsoleColor foregroundColor);
    void SetCursorPosition(int left, int top);
    void WriteAt(int left, int top, string text);
    void WriteCenteredAt(int top, string text);
    void PrintAt(int row, int column, string text, ConsoleColor backgroundColor, ConsoleColor foregroundColor);
    void PrintAt(int row, int column, string text);
    void SetCursorAt(int row, int column);
    void Clear();
    void Clear(char character);
    void Clear(ConsoleColor backgroundColor);
    void Clear(ConsoleColor backgroundColor, ConsoleColor foregroundColor);
    void Clear(char character, ConsoleColor backgroundColor, ConsoleColor foregroundColor);
    void WaitForKeyPressed();
    ConsoleKey ReadKey();
    void SetBackgroundColor(ConsoleColor backgroundColor);
    void SetForegroundColor(ConsoleColor foregroundColor);
    void SetBorderColor(ConsoleColor borderColor);
    void SetFlash(bool flash);
}

public class ConsoleService : IConsoleService
{
    private const int ScreenRows = 24;
    private const int ScreenCols = 32;
    private const int ScreenColPadding = 24;
    private const string EmptyLine = "                                ";

    private readonly TerminalSizeGuard _sizeGuard;

    public ConsoleService()
        : this(new TerminalSizeGuard())
    {
    }

    public ConsoleService(TerminalSizeGuard sizeGuard)
    {
        _sizeGuard = sizeGuard;
    }

    public void Initialise()
    {
        _sizeGuard.WaitUntilLargeEnough();
        Console.CursorVisible = false;
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.Clear();
    }

    public void Write(string text, ConsoleColor foregroundColor)
    {
        Console.ForegroundColor = foregroundColor;
        Console.Write(SanitizeForConsole(text));
    }

    /// <summary>
    ///     Writes the specified text to the console with a foreground and background color.
    /// </summary>
    /// <param name="text">The text to be written to the screen.</param>
    /// <param name="backgroundColor">The background color of the text.</param>
    /// <param name="foregroundColor">The foreground color of the text.</param>
    public void Write(string text, ConsoleColor backgroundColor, ConsoleColor foregroundColor)
    {
        ConsoleColor previousBackgroundColor = Console.BackgroundColor;
        ConsoleColor previousForegroundColor = Console.ForegroundColor;

        Console.BackgroundColor = backgroundColor;
        Console.ForegroundColor = foregroundColor;
        Console.Write(SanitizeForConsole(text));
        Console.BackgroundColor = previousBackgroundColor;
        Console.ForegroundColor = previousForegroundColor;
    }

    /// <summary>
    ///     Writes an empty line of text at a specific row.
    /// </summary>
    /// <param name="top">The row position of the cursor. Rows are numbered from top to bottom starting at 1.</param>
    public void WriteEmptyLineAt(int top)
    {
        WriteAt(1, top, EmptyLine);
    }

    /// <summary>
    ///     Writes an empty line of text at a specific row and with a specific background color.
    /// </summary>
    /// <param name="top">The row position of the cursor. Rows are numbered from top to bottom starting at 1.</param>
    /// <param name="backgroundColor">The background color of the line.</param>
    public void WriteEmptyLineAt(int top, ConsoleColor backgroundColor)
    {
        ConsoleColor previousBackgroundColor = Console.BackgroundColor;

        Console.BackgroundColor = backgroundColor;
        WriteAt(1, top, EmptyLine);
        Console.BackgroundColor = previousBackgroundColor;
    }

    /// <summary>
    ///     Writes the specified text to the console at the specified position and with a foreground and background colors.
    /// </summary>
    /// <param name="left">The column position of the cursor. Columns are numbered from left to right starting at 1.</param>
    /// <param name="top">The row position of the cursor. Rows are numbered from top to bottom starting at 1.</param>
    /// <param name="text">The text to be written to the screen.</param>
    /// <param name="backgroundColor">The background color of the text.</param>
    /// <param name="foregroundColor">The foreground color of the text.</param>
    public void WriteAt(int left, int top, string text, ConsoleColor backgroundColor, ConsoleColor foregroundColor)
    {
        ConsoleColor previousBackgroundColor = Console.BackgroundColor;
        ConsoleColor previousForegroundColor = Console.ForegroundColor;

        Console.BackgroundColor = backgroundColor;
        Console.ForegroundColor = foregroundColor;
        WriteAt(left, top, text);
        Console.BackgroundColor = previousBackgroundColor;
        Console.ForegroundColor = previousForegroundColor;
    }

    /// <summary>
    ///     Writes the specified text to the console at the specified position and with a foreground color.
    /// </summary>
    /// <param name="left">The column position of the cursor. Columns are numbered from left to right starting at 1.</param>
    /// <param name="top">The row position of the cursor. Rows are numbered from top to bottom starting at 1.</param>
    /// <param name="text">The text to be written to the screen.</param>
    /// <param name="foregroundColor">The foreground color of the text.</param>
    public void WriteAt(int left, int top, string text, ConsoleColor foregroundColor)
    {
        Console.ForegroundColor = foregroundColor;
        WriteAt(left, top, text);
    }

    /// <summary>
    ///     Sets the position of the cursor in the console screen.
    /// </summary>
    /// <param name="left">The column position of the cursor. Columns are numbered from left to right starting at 1.</param>
    /// <param name="top">The row position of the cursor. Rows are numbered from top to bottom starting at 1.</param>
    public void SetCursorPosition(int left, int top)
    {
        MoveCursor(ScreenColPadding + left - 1, top - 1);
    }

    /// <summary>
    ///     Writes the text representation of the specified value or values to the screen at the specified position.
    /// </summary>
    /// <param name="left">The column position of the cursor. Columns are numbered from left to right starting at 1.</param>
    /// <param name="top">The row position of the cursor. Rows are numbered from top to bottom starting at 1.</param>
    /// <param name="text">The text to be written to the screen.</param>
    public void WriteAt(int left, int top, string text)
    {
        SetCursorPosition(left, top);
        Console.Write(SanitizeForConsole(text));
    }

    public void WriteCenteredAt(int top, string text)
    {
        // Columns are 1-based, so the centred start column is one past the left margin.
        int left = Math.Max(1, (ScreenCols - text.Length) / 2 + 1);

        WriteAt(left, top, text);
    }

    /// <summary>
    ///     Writes the text at a position given as in Sinclair BASIC's PRINT AT: row first, and both counted from 0, unlike
    ///     <see cref="WriteAt(int, int, string)"/>.
    /// </summary>
    /// <param name="row">The row of the first character. Rows are numbered from top to bottom starting at 0.</param>
    /// <param name="column">The column of the first character. Columns are numbered from left to right starting at 0.</param>
    /// <param name="text">The text to be written to the screen.</param>
    public void PrintAt(int row, int column, string text)
    {
        SetCursorAt(row, column);
        Console.Write(SanitizeForConsole(text));
    }

    public void PrintAt(int row, int column, string text, ConsoleColor backgroundColor, ConsoleColor foregroundColor)
    {
        ConsoleColor previousBackgroundColor = Console.BackgroundColor;
        ConsoleColor previousForegroundColor = Console.ForegroundColor;

        Console.BackgroundColor = backgroundColor;
        Console.ForegroundColor = foregroundColor;
        PrintAt(row, column, text);
        Console.BackgroundColor = previousBackgroundColor;
        Console.ForegroundColor = previousForegroundColor;
    }

    /// <summary>
    ///     Sets the position of the cursor as in Sinclair BASIC's PRINT AT: row first, and both counted from 0, unlike
    ///     <see cref="SetCursorPosition(int, int)"/>.
    /// </summary>
    /// <param name="row">The row position of the cursor. Rows are numbered from top to bottom starting at 0.</param>
    /// <param name="column">The column position of the cursor. Columns are numbered from left to right starting at 0.</param>
    public void SetCursorAt(int row, int column)
    {
        if (row is < 0 or > ScreenRows)
        {
            throw new ArgumentOutOfRangeException(nameof(row));
        }

        MoveCursor(ScreenColPadding + column, row);
    }

    /// <summary>
    ///     Moves the cursor to a window position. If the player has shrunk the window below the size the game needs,
    ///     it waits for them to enlarge it, then repaints the background that the waiting message replaced.
    /// </summary>
    private void MoveCursor(int windowColumn, int windowRow)
    {
        _sizeGuard.MoveCursor(
            () => Console.SetCursorPosition(windowColumn, windowRow),
            afterWaiting: () =>
            {
                ConsoleColor previousBackgroundColor = Console.BackgroundColor;

                Console.CursorVisible = false;
                Console.BackgroundColor = ConsoleColor.DarkMagenta;
                Console.Clear();
                Console.BackgroundColor = previousBackgroundColor;
            });
    }

    /// <summary>
    ///     Clears the screen.
    /// </summary>
    public void Clear()
    {
        for (int row = 1; row <= ScreenRows; row++)
        {
            WriteEmptyLineAt(row);
        }
    }

    /// <summary>
    ///     Clears the screen with a specific character.
    /// </summary>
    /// <param name="character">The character to be written to the entire screen.</param>
    public void Clear(char character)
    {
        for (int row = 1; row <= ScreenRows; row++)
        {
            for (int col = 1; col <= ScreenCols; col++)
            {
                WriteAt(col, row, character.ToString());
            }
        }
    }

    /// <summary>
    ///     Clears the console buffer and corresponding console window of display information with the specified background color.
    /// </summary>
    /// <param name="backgroundColor">The background color to clear the screen.</param>
    public void Clear(ConsoleColor backgroundColor)
    {
        ConsoleColor previousBackgroundColor = Console.BackgroundColor;
        Console.BackgroundColor = backgroundColor;
        Clear();
        Console.BackgroundColor = previousBackgroundColor;
    }

    /// <summary>
    ///     Clears the console buffer and corresponding console window of display information with the specified background color.
    /// </summary>
    /// <param name="backgroundColor">The background color to clear the screen.</param>
    /// <param name="foregroundColor">The foreground color to be set after clearing the screen.</param>
    public void Clear(ConsoleColor backgroundColor, ConsoleColor foregroundColor)
    {
        Console.BackgroundColor = backgroundColor;
        Console.ForegroundColor = foregroundColor;
        Clear();
    }

    /// <summary>
    ///     Clears the console buffer and corresponding console window of display information with the specified character, foreground and background color.
    /// </summary>
    /// <param name="character">The caracter to print at all the positions on screen.</param>
    /// <param name="backgroundColor">The background color to clear the screen.</param>
    /// <param name="foregroundColor">The foreground color to be set after clearing the screen.</param>
    public void Clear(char character, ConsoleColor backgroundColor, ConsoleColor foregroundColor)
    {
        Console.BackgroundColor = backgroundColor;
        Console.ForegroundColor = foregroundColor;
        Clear(character);
    }

    public void WaitForKeyPressed()
    {
        Console.ReadKey(true);
    }

    public ConsoleKey ReadKey()
    {
        return Console.ReadKey(true).Key;
    }

    public void SetBackgroundColor(ConsoleColor backgroundColor)
    {
        Console.BackgroundColor = backgroundColor;
    }

    public void SetForegroundColor(ConsoleColor foregroundColor)
    {
        Console.ForegroundColor = foregroundColor;
    }

    public void SetBorderColor(ConsoleColor borderColor)
    {
        // Border color is used by graphical ZX Spectrum displays; no-op in standard console.
    }

    public void SetFlash(bool flash)
    {
        // Flash attribute is used by graphical ZX Spectrum displays; no-op in standard console.
    }

    private static string SanitizeForConsole(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        char[] chars = text.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (chars[i] >= '\u0080' && chars[i] <= '\u00BF')
            {
                chars[i] = ' ';
            }
        }
        return new string(chars);
    }
}
