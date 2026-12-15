using Dictator.Core.Models;
using Dictator.Core.Services;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class ScoreServiceTests
{
    private Mock<IGroupService> _groupServiceMock = null!;
    private Mock<IGovernmentService> _governmentServiceMock = null!;
    private Mock<IAccountService> _accountServiceMock = null!;
    private Mock<IHighScoreStore> _highScoreStoreMock = null!;
    private ScoreService _scoreService = null!;

    [SetUp]
    public void SetUp()
    {
        _groupServiceMock = new Mock<IGroupService>();
        _governmentServiceMock = new Mock<IGovernmentService>();
        _accountServiceMock = new Mock<IAccountService>();
        _highScoreStoreMock = new Mock<IHighScoreStore>();

        _scoreService = new ScoreService(
            _accountServiceMock.Object,
            _groupServiceMock.Object,
            _governmentServiceMock.Object,
            _highScoreStoreMock.Object);
    }

    [Test]
    public void GetCurrentScore_ShouldReturnCorrectScore()
    {
        // Arrange
        _groupServiceMock.Setup(g => g.GetTotalPopularity()).Returns(50);
        _governmentServiceMock.Setup(g => g.GetMonth()).Returns(12);
        _accountServiceMock.Setup(a => a.GetSwissBankAccountBalance()).Returns(1000);
        _governmentServiceMock.Setup(g => g.GetHighScore()).Returns(200);
        _governmentServiceMock.Setup(g => g.IsPlayerAlive()).Returns(true);

        // Act
        Score score = _scoreService.GetCurrentScore();

        // Assert
        Assert.That(score.TotalPopularity, Is.EqualTo(50));
        Assert.That(score.MonthsInOffice, Is.EqualTo(12));
        Assert.That(score.PointsForMonthsInOffice, Is.EqualTo(36));  // 12 * 3
        Assert.That(score.MoneyGrabbed, Is.EqualTo(1000));
        Assert.That(score.PointsForMoneyGrabbing, Is.EqualTo(100));  // 1000 / 10
        Assert.That(score.HighestScore, Is.EqualTo(200));
        Assert.That(score.PointsForStayingAlive, Is.EqualTo(10));
        Assert.That(score.TotalScore, Is.EqualTo(50 + 36 + 100 + 10));
    }

    [Test]
    public void GetCurrentScore_WhenPlayerIsDead_DoesNotAwardStayingAliveOrMoneyGrabbingPoints()
    {
        // Arrange
        _groupServiceMock.Setup(g => g.GetTotalPopularity()).Returns(20);
        _governmentServiceMock.Setup(g => g.GetMonth()).Returns(5);
        _accountServiceMock.Setup(a => a.GetSwissBankAccountBalance()).Returns(300);
        _governmentServiceMock.Setup(g => g.GetHighScore()).Returns(80);
        _governmentServiceMock.Setup(g => g.IsPlayerAlive()).Returns(false);

        // Act
        Score score = _scoreService.GetCurrentScore();

        // Assert
        Assert.That(score.TotalPopularity, Is.EqualTo(20));
        Assert.That(score.MonthsInOffice, Is.EqualTo(5));
        Assert.That(score.PointsForMonthsInOffice, Is.EqualTo(15));
        Assert.That(score.MoneyGrabbed, Is.EqualTo(300));
        Assert.That(score.PointsForMoneyGrabbing, Is.EqualTo(0));
        Assert.That(score.PointsForStayingAlive, Is.EqualTo(0));
        Assert.That(score.TotalScore, Is.EqualTo(35));
    }

    [Test]
    public void GetCurrentHighScore_ShouldReturnHighScoreFromGovernmentService()
    {
        // Arrange
        int lastHighScore = 250;
        _governmentServiceMock.Setup(g => g.GetHighScore()).Returns(lastHighScore);

        // Act
        int highScore = _scoreService.GetCurrentHighScore();

        // Assert
        Assert.That(highScore, Is.EqualTo(lastHighScore));
    }

    [Test]
    public void SaveHighScore_ShouldSetNewHighScore_WhenCurrentScoreIsHigher()
    {
        // Arrange
        _groupServiceMock.Setup(g => g.GetTotalPopularity()).Returns(100);
        _governmentServiceMock.Setup(g => g.GetMonth()).Returns(10);
        _accountServiceMock.Setup(a => a.GetSwissBankAccountBalance()).Returns(500);
        _governmentServiceMock.Setup(g => g.GetHighScore()).Returns(150); // Existing high score
        _governmentServiceMock.Setup(g => g.IsPlayerAlive()).Returns(true);

        // Act
        _scoreService.SaveHighScore();

        // Assert
        int expectedNewHighScore = 100 + (10 * 3) + (500 / 10) + 10;
        _governmentServiceMock.Verify(g => g.SetHighScore(expectedNewHighScore), Times.Once);
        _highScoreStoreMock.Verify(s => s.SaveHighScore(expectedNewHighScore), Times.Once);
    }

    [Test]
    public void SaveHighScore_ShouldNotSetNewHighScore_WhenCurrentScoreIsNotHigher()
    {
        // Arrange
        _groupServiceMock.Setup(g => g.GetTotalPopularity()).Returns(50);
        _governmentServiceMock.Setup(g => g.GetMonth()).Returns(10);
        _accountServiceMock.Setup(a => a.GetSwissBankAccountBalance()).Returns(500);
        _governmentServiceMock.Setup(g => g.GetHighScore()).Returns(200); // Higher existing high score
        _governmentServiceMock.Setup(g => g.IsPlayerAlive()).Returns(true);

        // Act
        _scoreService.SaveHighScore();

        // Assert
        _governmentServiceMock.Verify(g => g.SetHighScore(It.IsAny<int>()), Times.Never);
        _highScoreStoreMock.Verify(s => s.SaveHighScore(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public void GetCurrentHighScore_WhenPersistedStoreScoreExceedsSessionScore_ReturnsPersistedScore()
    {
        // Arrange
        _governmentServiceMock.Setup(g => g.GetHighScore()).Returns(0);
        _highScoreStoreMock.Setup(s => s.LoadHighScore()).Returns(310);

        // Act
        int highScore = _scoreService.GetCurrentHighScore();

        // Assert
        Assert.That(highScore, Is.EqualTo(310));
    }
}
