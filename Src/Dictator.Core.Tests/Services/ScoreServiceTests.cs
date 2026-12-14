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
        Assert.AreEqual(50, score.TotalPopularity);
        Assert.AreEqual(12, score.MonthsInOffice);
        Assert.AreEqual(36, score.PointsForMonthsInOffice);  // 12 * 3
        Assert.AreEqual(1000, score.MoneyGrabbed);
        Assert.AreEqual(100, score.PointsForMoneyGrabbing);  // 1000 / 10
        Assert.AreEqual(200, score.HighestScore);
        Assert.AreEqual(10, score.PointsForStayingAlive);
        Assert.AreEqual(50 + 36 + 100 + 10, score.TotalScore);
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
        Assert.AreEqual(20, score.TotalPopularity);
        Assert.AreEqual(5, score.MonthsInOffice);
        Assert.AreEqual(15, score.PointsForMonthsInOffice);
        Assert.AreEqual(300, score.MoneyGrabbed);
        Assert.AreEqual(0, score.PointsForMoneyGrabbing);
        Assert.AreEqual(0, score.PointsForStayingAlive);
        Assert.AreEqual(35, score.TotalScore);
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
        Assert.AreEqual(lastHighScore, highScore);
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
        Assert.AreEqual(310, highScore);
    }
}
