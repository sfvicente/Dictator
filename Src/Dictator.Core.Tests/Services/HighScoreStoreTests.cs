using System;
using System.IO;
using Dictator.Core.Services;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class HighScoreStoreTests
{
    private string _tempDirectory = null!;

    [SetUp]
    public void SetUp()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "DictatorTests_" + Guid.NewGuid().ToString("N"));
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }

    [Test]
    public void InMemoryHighScoreStore_SavesOnlyHigherScores()
    {
        var store = new InMemoryHighScoreStore();

        Assert.That(store.LoadHighScore(), Is.EqualTo(0));

        store.SaveHighScore(120);
        Assert.That(store.LoadHighScore(), Is.EqualTo(120));

        store.SaveHighScore(80);
        Assert.That(store.LoadHighScore(), Is.EqualTo(120));
    }

    [Test]
    public void FileHighScoreStore_WhenFileDoesNotExist_ReturnsZero()
    {
        string filePath = Path.Combine(_tempDirectory, "nested", "highscore.txt");
        var store = new FileHighScoreStore(filePath);

        Assert.That(store.LoadHighScore(), Is.EqualTo(0));
    }

    [Test]
    public void FileHighScoreStore_SaveAndLoadAcrossInstances_PersistsHighScore()
    {
        string filePath = Path.Combine(_tempDirectory, "nested", "highscore.txt");
        var writerStore = new FileHighScoreStore(filePath);

        writerStore.SaveHighScore(275);

        var readerStore = new FileHighScoreStore(filePath);
        Assert.That(readerStore.LoadHighScore(), Is.EqualTo(275));
    }

    [Test]
    public void FileHighScoreStore_WhenFileContainsMalformedText_ReturnsZero()
    {
        Directory.CreateDirectory(_tempDirectory);
        string filePath = Path.Combine(_tempDirectory, "highscore.txt");
        File.WriteAllText(filePath, "not-a-number");

        var store = new FileHighScoreStore(filePath);

        Assert.That(store.LoadHighScore(), Is.EqualTo(0));
    }
}
