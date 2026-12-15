using Dictator.Core.Services;
using Dictator.Core.Models;
using System.Linq;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class AudienceServiceTests
{
    private Mock<IGameState> _gameStateMock = null!;
    private Mock<IRandomService> _randomServiceMock = null!;
    private Mock<IAccountService> _accountServiceMock = null!;
    private Mock<IGroupService> _groupServiceMock = null!;
    private AudienceService _audienceService = null!;

    [SetUp]
    public void SetUp()
    {
        _gameStateMock = new Mock<IGameState>();
        _randomServiceMock = new Mock<IRandomService>();
        _accountServiceMock = new Mock<IAccountService>();
        _groupServiceMock = new Mock<IGroupService>();

        _audienceService = new AudienceService(
            _gameStateMock.Object,
            _randomServiceMock.Object,
            _accountServiceMock.Object,
            _groupServiceMock.Object);
    }

    [Test]
    public void SelectRandomUnusedAudienceRequest_ShouldReturnRandomUnusedAudience()
    {
        // Arrange
        var audience1 = new Audience(GroupType.Army, 10, 20, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
        var audience2 = new Audience(GroupType.Peasants, 20, 30, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
        var audience3 = new Audience(GroupType.Landowners, 30, 40, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
        var audiences = new Audience[] { audience1, audience2, audience3 };
        _gameStateMock.Setup(g => g.GetAudiences()).Returns(audiences);
        _randomServiceMock
            .Setup(r => r.Next(It.IsAny<int>()))
            .Returns(1);

        // Act
        var result = _audienceService.SelectRandomUnusedAudienceRequest();

        // Assert
        Assert.That(result, Is.EqualTo(audience2));
        Assert.That(result.HasBeenUsed, Is.True);
    }

    [Test]
    public void AcceptAudienceRequest_ShouldApplyChangesToPopularityStrengthAndTreasury()
    {
        // Arrange
        var audience = new Audience(GroupType.Army, 10, 20, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

        // Act
        _audienceService.AcceptAudienceRequest(audience);

        // Assert
        _groupServiceMock.Verify(g => g.ApplyPopularityChange(audience.GroupPopularityChanges), Times.Once);
        _groupServiceMock.Verify(g => g.ApplyStrengthChange(audience.GroupStrengthChanges), Times.Once);
        _accountServiceMock.Verify(a => a.ApplyTreasuryChanges(audience.Cost, audience.MonthlyCost), Times.Once);
    }

    [Test]
    public void RefuseAudienceRequest_ShouldDecreasePopularityWithRequester()
    {
        // Arrange
        var audience = new Audience(GroupType.Army, -8, 0, "PLMMIMLM", "NMNKMM", "ATTACK GUERILLA BASES in LEFTOTO");

        // Act
        _audienceService.RefuseAudienceRequest(audience);

        // Assert
        _groupServiceMock.Verify(g => g.DecreasePopularity(GroupType.Army, 'P' - 'M'), Times.Once);
    }

    [Test]
    public void GetUnusedAudiences_WhenAudiencesAreUnused_ShouldReturnAllUnusedAudiences()
    {
        // Arrange
        var audience1 = new Audience(GroupType.Army, 10, 20, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
        var audience2 = new Audience(GroupType.Peasants, 20, 30, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
        var audience3 = new Audience(GroupType.Landowners, 30, 40, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
        var audiences = new Audience[] { audience1, audience2, audience3 };
        _gameStateMock.Setup(g => g.GetAudiences()).Returns(audiences);

        // Act
        var result = _audienceService.GetUnusedAudiences();

        // Assert
        Assert.That(result.Count, Is.EqualTo(3));
        Assert.That(result.Contains(audience1), Is.True);
        Assert.That(result.Contains(audience2), Is.True);
        Assert.That(result.Contains(audience3), Is.True);
    }

    [Test]
    public void GetUnusedAudiences_WhenNoUnusedAudiencesExist_ShouldResetAllAudiencesAndReturnAllAudiences()
    {
        // Arrange
        var audience1 = new Audience(GroupType.Army, 10, 20, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
        var audience2 = new Audience(GroupType.Peasants, 20, 30, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
        var audience3 = new Audience(GroupType.Landowners, 30, 40, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

        audience1.HasBeenUsed = true;
        audience2.HasBeenUsed = true;
        audience3.HasBeenUsed = true;

        var audiences = new Audience[] { audience1, audience2, audience3 };
        _gameStateMock.Setup(g => g.GetAudiences()).Returns(audiences);

        // Act
        var result = _audienceService.GetUnusedAudiences();

        // Assert
        Assert.That(result.Count, Is.EqualTo(3));
        Assert.That(result.Any(a => a.HasBeenUsed), Is.False);
    }
}
