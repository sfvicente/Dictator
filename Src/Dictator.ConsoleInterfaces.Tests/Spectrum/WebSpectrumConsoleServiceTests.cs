using Dictator.Web;
using Dictator.Web.Services;

namespace Dictator.ConsoleInterfaces.Tests.Spectrum;

[TestFixture]
public class WebSpectrumConsoleServiceTests
{
    private WebSpectrumConsoleService _console = null!;

    [SetUp]
    public void SetUp()
    {
        _console = new WebSpectrumConsoleService();
    }

    [Test]
    public void Constructor_Initializes32By24BufferClearedToBlackAndWhiteWithDarkBlueBorder()
    {
        SpectrumCell[,] snapshot = _console.GetBufferSnapshot();

        Assert.That(snapshot.GetLength(0), Is.EqualTo(WebSpectrumConsoleService.Rows));
        Assert.That(snapshot.GetLength(1), Is.EqualTo(WebSpectrumConsoleService.Columns));
        Assert.That(_console.BorderColor, Is.EqualTo(ConsoleColor.DarkBlue));
        Assert.That(_console.IsWaitingForKey, Is.False);

        for (int r = 0; r < WebSpectrumConsoleService.Rows; r++)
        {
            for (int c = 0; c < WebSpectrumConsoleService.Columns; c++)
            {
                Assert.That(snapshot[r, c], Is.EqualTo(new SpectrumCell(' ', ConsoleColor.Black, ConsoleColor.White, false)));
            }
        }
    }

    [Test]
    public void Clear_WithCustomCharacterAndColors_PopulatesEntireBufferAndResetsFlashOnClearedCells()
    {
        _console.SetFlash(true);
        _console.WriteAt(5, 5, "X", ConsoleColor.Red, ConsoleColor.Yellow);

        _console.Clear('#', ConsoleColor.Blue, ConsoleColor.Cyan);

        SpectrumCell[,] snapshot = _console.GetBufferSnapshot();
        Assert.That(snapshot[0, 0], Is.EqualTo(new SpectrumCell('#', ConsoleColor.Blue, ConsoleColor.Cyan, false)));
        Assert.That(snapshot[4, 4], Is.EqualTo(new SpectrumCell('#', ConsoleColor.Blue, ConsoleColor.Cyan, false)));
        Assert.That(snapshot[23, 31], Is.EqualTo(new SpectrumCell('#', ConsoleColor.Blue, ConsoleColor.Cyan, false)));
    }

    [Test]
    public void WriteAt_UsesOneBasedCoordinatesAndPreservesPreviousColors()
    {
        _console.Clear(ConsoleColor.Black, ConsoleColor.White);

        _console.WriteAt(3, 2, "HI", ConsoleColor.Red, ConsoleColor.Yellow);
        _console.WriteAt(5, 2, "!");

        SpectrumCell[,] snapshot = _console.GetBufferSnapshot();
        Assert.That(snapshot[1, 2], Is.EqualTo(new SpectrumCell('H', ConsoleColor.Red, ConsoleColor.Yellow, false)));
        Assert.That(snapshot[1, 3], Is.EqualTo(new SpectrumCell('I', ConsoleColor.Red, ConsoleColor.Yellow, false)));
        Assert.That(snapshot[1, 4], Is.EqualTo(new SpectrumCell('!', ConsoleColor.Black, ConsoleColor.White, false)));
    }

    [TestCase("AB", 15)]
    [TestCase("ABCD", 14)]
    [TestCase("ABC", 14)]
    [TestCase("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123", 1)]
    [TestCase("ABCDEFGHIJKLMNOPQRSTUVWXYZ012345", 0)]
    public void WriteCenteredAt_LeavesEqualMarginsOnBothSides(string text, int expectedFirstColumn)
    {
        _console.WriteCenteredAt(5, text);

        SpectrumCell[,] snapshot = _console.GetBufferSnapshot();
        int lastColumn = expectedFirstColumn + text.Length - 1;
        int leftMargin = expectedFirstColumn;
        int rightMargin = WebSpectrumConsoleService.Columns - 1 - lastColumn;

        Assert.That(snapshot[4, expectedFirstColumn].Character, Is.EqualTo(text[0]));
        Assert.That(snapshot[4, lastColumn].Character, Is.EqualTo(text[^1]));
        Assert.That(rightMargin - leftMargin, Is.InRange(0, 1));
        if (expectedFirstColumn > 0)
        {
            Assert.That(snapshot[4, expectedFirstColumn - 1].Character, Is.EqualTo(' '));
        }
    }

    [Test]
    public void PrintAt_UsesZeroBasedCoordinatesMatchingSpectrumBasic()
    {
        _console.PrintAt(0, 0, "A", ConsoleColor.Green, ConsoleColor.Black);
        _console.PrintAt(23, 31, "Z", ConsoleColor.Magenta, ConsoleColor.White);

        SpectrumCell[,] snapshot = _console.GetBufferSnapshot();
        Assert.That(snapshot[0, 0], Is.EqualTo(new SpectrumCell('A', ConsoleColor.Green, ConsoleColor.Black, false)));
        Assert.That(snapshot[23, 31], Is.EqualTo(new SpectrumCell('Z', ConsoleColor.Magenta, ConsoleColor.White, false)));
    }

    [Test]
    public void WriteAt_WhenTextExceedsColumn32_WrapsOntoNextRow()
    {
        _console.WriteAt(31, 4, "ABCD", ConsoleColor.Black, ConsoleColor.Yellow);

        SpectrumCell[,] snapshot = _console.GetBufferSnapshot();
        Assert.That(snapshot[3, 30].Character, Is.EqualTo('A'));
        Assert.That(snapshot[3, 31].Character, Is.EqualTo('B'));
        Assert.That(snapshot[4, 0].Character, Is.EqualTo('C'));
        Assert.That(snapshot[4, 1].Character, Is.EqualTo('D'));
    }

    [Test]
    public void GetSerializedBuffer_BitPacksCharacterBackgroundForegroundAndFlashCorrectly()
    {
        _console.SetFlash(true);
        _console.PrintAt(1, 2, "Q", ConsoleColor.Red, ConsoleColor.Yellow);
        _console.SetFlash(false);

        int[] packed = _console.GetSerializedBuffer();

        Assert.That(packed.Length, Is.EqualTo(WebSpectrumConsoleService.Rows * WebSpectrumConsoleService.Columns));

        int cellIndex = (1 * WebSpectrumConsoleService.Columns) + 2;
        int expected = 'Q'
            | (((int)ConsoleColor.Red & 0x0F) << 16)
            | (((int)ConsoleColor.Yellow & 0x0F) << 20)
            | (1 << 24);

        Assert.That(packed[cellIndex], Is.EqualTo(expected));
    }

    [Test]
    public void SetBorderColor_UpdatesBorderColorAndRaisesOnScreenUpdated()
    {
        int updateCount = 0;
        _console.OnScreenUpdated += () => updateCount++;

        _console.SetBorderColor(ConsoleColor.Red);

        Assert.That(_console.BorderColor, Is.EqualTo(ConsoleColor.Red));
        Assert.That(updateCount, Is.EqualTo(1));
    }

    [Test]
    public async Task WaitForKeyAsync_WhenKeyAlreadyQueued_ReturnsImmediatelyWithoutEnteringWaitingState()
    {
        var waitingStates = new List<bool>();
        _console.OnWaitingForKeyChanged += state => waitingStates.Add(state);

        _console.SubmitKey(ConsoleKey.Y);
        ConsoleKey key = await _console.WaitForKeyAsync();

        Assert.That(key, Is.EqualTo(ConsoleKey.Y));
        Assert.That(_console.IsWaitingForKey, Is.False);
        Assert.That(waitingStates, Is.Empty);
    }

    [Test]
    public async Task WaitForKeyAsync_WhenQueueEmpty_EntersWaitingStateUntilKeySubmitted()
    {
        var waitingStates = new List<bool>();
        _console.OnWaitingForKeyChanged += state => waitingStates.Add(state);

        Task<ConsoleKey> waitTask = _console.WaitForKeyAsync();

        Assert.That(_console.IsWaitingForKey, Is.True);
        Assert.That(waitTask.IsCompleted, Is.False);

        _console.SubmitKey(ConsoleKey.D4);
        ConsoleKey key = await waitTask;

        Assert.That(key, Is.EqualTo(ConsoleKey.D4));
        Assert.That(_console.IsWaitingForKey, Is.False);
        Assert.That(waitingStates, Is.EqualTo(new[] { true, false }));
    }

    [Test]
    public async Task WaitForDecisionKeyAsync_DiscardsKeysPressedBeforeTheDecisionWasShown()
    {
        _console.SubmitKey(ConsoleKey.Spacebar);
        _console.SubmitKey(ConsoleKey.N);

        Task<ConsoleKey> waitTask = _console.WaitForDecisionKeyAsync();

        Assert.That(waitTask.IsCompleted, Is.False, "Keys queued before the decision must not answer it.");
        Assert.That(_console.IsWaitingForKey, Is.True);

        _console.SubmitKey(ConsoleKey.Y);

        Assert.That(await waitTask, Is.EqualTo(ConsoleKey.Y));
    }

    [Test]
    public async Task WaitForKeyAsync_AfterDecision_DoesNotReceiveDiscardedKeys()
    {
        _console.SubmitKey(ConsoleKey.N);
        Task<ConsoleKey> decisionTask = _console.WaitForDecisionKeyAsync();
        _console.SubmitKey(ConsoleKey.Y);
        await decisionTask;

        Task<ConsoleKey> nextTask = _console.WaitForKeyAsync();

        Assert.That(nextTask.IsCompleted, Is.False, "The discarded key must not resurface on the next screen.");
        _console.SubmitKey(ConsoleKey.Spacebar);
        Assert.That(await nextTask, Is.EqualTo(ConsoleKey.Spacebar));
    }
}
