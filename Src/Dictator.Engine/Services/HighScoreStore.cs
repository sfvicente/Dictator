using System;
using System.Globalization;
using System.IO;

namespace Dictator.Core.Services;

public interface IHighScoreStore
{
    int LoadHighScore();
    void SaveHighScore(int highScore);
}

public class InMemoryHighScoreStore : IHighScoreStore
{
    private int _highScore;

    public int LoadHighScore() => _highScore;

    public void SaveHighScore(int highScore)
    {
        if (highScore > _highScore)
        {
            _highScore = highScore;
        }
    }
}

public class FileHighScoreStore : IHighScoreStore
{
    private readonly string _filePath;

    public FileHighScoreStore()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Dictator",
            "highscore.txt"))
    {
    }

    public FileHighScoreStore(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _filePath = filePath;
    }

    public int LoadHighScore()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return 0;
            }

            string content = File.ReadAllText(_filePath).Trim();
            if (int.TryParse(content, NumberStyles.Integer, CultureInfo.InvariantCulture, out int score) && score >= 0)
            {
                return score;
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        return 0;
    }

    public void SaveHighScore(int highScore)
    {
        if (highScore < 0)
        {
            return;
        }

        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_filePath, highScore.ToString(CultureInfo.InvariantCulture));
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
