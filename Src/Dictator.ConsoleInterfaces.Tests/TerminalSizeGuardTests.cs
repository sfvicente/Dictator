using System;
using System.Collections.Generic;
using System.IO;
using Dictator.ConsoleInterface;

namespace Dictator.ConsoleInterfaces.Tests;

[TestFixture]
public class TerminalSizeGuardTests
{
    private List<string> _messages = null!;
    private int _pauses;

    [SetUp]
    public void SetUp()
    {
        _messages = [];
        _pauses = 0;
    }

    private TerminalSizeGuard CreateGuard(params (int Width, int Height)[] sizes)
    {
        int read = 0;

        return new TerminalSizeGuard(
            () => sizes[Math.Min(read++, sizes.Length - 1)],
            message => _messages.Add(message),
            () => _pauses++);
    }

    [TestCase(56, 24, true)]
    [TestCase(120, 40, true)]
    [TestCase(55, 24, false)]
    [TestCase(56, 23, false)]
    [TestCase(0, 0, false)]
    public void IsLargeEnough_RequiresTheScreenAndItsPaddingToFit(int width, int height, bool expected)
    {
        Assert.That(TerminalSizeGuard.IsLargeEnough(width, height), Is.EqualTo(expected));
    }

    [Test]
    public void BuildMessage_NamesTheRequiredAndCurrentSizes()
    {
        string message = TerminalSizeGuard.BuildMessage(40, 20);

        Assert.That(message, Does.Contain("56 x 24"));
        Assert.That(message, Does.Contain("40 x 20"));
        Assert.That(message, Does.Contain("Ctrl+C"));
    }

    [Test]
    public void WaitUntilLargeEnough_WhenTheWindowIsLargeEnough_ReturnsAtOnceWithoutAMessage()
    {
        TerminalSizeGuard guard = CreateGuard((80, 25));

        bool hadToWait = guard.WaitUntilLargeEnough();

        Assert.That(hadToWait, Is.False);
        Assert.That(_messages, Is.Empty);
        Assert.That(_pauses, Is.Zero);
    }

    [Test]
    public void WaitUntilLargeEnough_WhenTheWindowIsTooSmall_WaitsUntilThePlayerEnlargesIt()
    {
        TerminalSizeGuard guard = CreateGuard((40, 20), (40, 20), (40, 20), (56, 24));

        bool hadToWait = guard.WaitUntilLargeEnough();

        Assert.That(hadToWait, Is.True);
        Assert.That(_pauses, Is.EqualTo(3));
    }

    [Test]
    public void WaitUntilLargeEnough_ShowsTheMessageAgainOnlyWhenTheSizeChanges()
    {
        TerminalSizeGuard guard = CreateGuard((40, 20), (40, 20), (50, 22), (50, 22), (60, 30));

        guard.WaitUntilLargeEnough();

        Assert.That(_messages, Is.EqualTo(new[]
        {
            TerminalSizeGuard.BuildMessage(40, 20),
            TerminalSizeGuard.BuildMessage(50, 22)
        }));
    }

    [Test]
    public void WaitUntilLargeEnough_WhenThereIsNoWindowToMeasure_ReturnsWithoutWaiting()
    {
        var guard = new TerminalSizeGuard(
            () => throw new IOException("The handle is invalid."),
            message => _messages.Add(message),
            () => _pauses++);

        bool hadToWait = guard.WaitUntilLargeEnough();

        Assert.That(hadToWait, Is.False);
        Assert.That(_messages, Is.Empty);
        Assert.That(_pauses, Is.Zero);
    }
}
