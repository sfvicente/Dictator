using Dictator.Web.Services;
using Microsoft.AspNetCore.Components.Web;

namespace Dictator.Web.Tests;

[TestFixture]
public class WebKeyboardTests
{
    [TestCase("y", ConsoleKey.Y)]
    [TestCase("Y", ConsoleKey.Y)]
    [TestCase("n", ConsoleKey.N)]
    [TestCase("0", ConsoleKey.D0)]
    [TestCase("1", ConsoleKey.D1)]
    [TestCase("6", ConsoleKey.D6)]
    [TestCase("9", ConsoleKey.D9)]
    [TestCase("Enter", ConsoleKey.Enter)]
    public void ToGameKey_WithAKeyTheGameUses_ReturnsThatKey(string key, ConsoleKey expected)
    {
        Assert.That(WebKeyboard.ToGameKey(new KeyboardEventArgs { Key = key }), Is.EqualTo(expected));
    }

    [TestCase(" ")]
    [TestCase("q")]
    [TestCase("é")]
    [TestCase("?")]
    [TestCase("Escape")]
    [TestCase("ArrowDown")]
    public void ToGameKey_WithAnyOtherKey_CountsAsAnyKey(string key)
    {
        Assert.That(WebKeyboard.ToGameKey(new KeyboardEventArgs { Key = key }), Is.EqualTo(ConsoleKey.Spacebar));
    }

    [TestCase("Shift")]
    [TestCase("Control")]
    [TestCase("AltGraph")]
    [TestCase("CapsLock")]
    [TestCase("Tab")]
    [TestCase("F5")]
    [TestCase("F11")]
    [TestCase("PrintScreen")]
    [TestCase("AudioVolumeUp")]
    [TestCase("Unidentified")]
    [TestCase("")]
    [TestCase(null)]
    public void ToGameKey_WithABrowserOrSystemKey_IsIgnored(string? key)
    {
        Assert.That(WebKeyboard.ToGameKey(new KeyboardEventArgs { Key = key! }), Is.Null);
    }

    [Test]
    public void ToGameKey_WithABrowserShortcut_IsIgnored()
    {
        Assert.Multiple(() =>
        {
            Assert.That(WebKeyboard.ToGameKey(new KeyboardEventArgs { Key = "c", CtrlKey = true }), Is.Null);
            Assert.That(WebKeyboard.ToGameKey(new KeyboardEventArgs { Key = "ArrowLeft", AltKey = true }), Is.Null);
            Assert.That(WebKeyboard.ToGameKey(new KeyboardEventArgs { Key = "n", MetaKey = true }), Is.Null);
        });
    }

    [Test]
    public void ToGameKey_WithShiftHeld_StillCounts()
    {
        // Some keyboard layouts, such as French, need Shift to type a digit.
        Assert.That(WebKeyboard.ToGameKey(new KeyboardEventArgs { Key = "3", ShiftKey = true }), Is.EqualTo(ConsoleKey.D3));
    }

    [TestCase("Enter", true)]
    [TestCase(" ", true)]
    [TestCase("y", false)]
    [TestCase("1", false)]
    [TestCase("Escape", false)]
    public void PressesButton_IsTrueOnlyForEnterAndSpace(string key, bool expected)
    {
        Assert.That(WebKeyboard.PressesButton(new KeyboardEventArgs { Key = key }), Is.EqualTo(expected));
    }

    [Test]
    public void ToGameKey_WithAHeldDownKeyRepeating_IsIgnored()
    {
        Assert.That(WebKeyboard.ToGameKey(new KeyboardEventArgs { Key = "y", Repeat = true }), Is.Null);
    }
}
