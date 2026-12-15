using Dictator.Core.Models;
using Dictator.Core.Services;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class ReportServiceTests
{
    private Mock<IAccountService> _mockAccountService = null!;
    private Mock<IGroupService> _mockGroupService = null!;
    private Mock<IStatsService> _mockPopularityService = null!;
    private Mock<IGovernmentService> _mockGovernmentService = null!;
    private ReportService _reportService = null!;

    [SetUp]
    public void Setup()
    {
        _mockAccountService = new Mock<IAccountService>();
        _mockGroupService = new Mock<IGroupService>();
        _mockPopularityService = new Mock<IStatsService>();
        _mockGovernmentService = new Mock<IGovernmentService>();
        _reportService = new ReportService(
            _mockAccountService.Object,
            _mockGroupService.Object,
            _mockPopularityService.Object,
            _mockGovernmentService.Object);
    }

    [Test]
    public void RequestPoliceReport_ReturnsValidRequest()
    {
        // Arrange
        _mockAccountService.Setup(x => x.GetTreasuryBalance()).Returns(100);
        _mockGroupService.Setup(x => x.GetPopularityByGroupType(GroupType.SecretPolice)).Returns(80);
        _mockGroupService.Setup(x => x.GetStrengthByGroupType(GroupType.SecretPolice)).Returns(90);
        _mockPopularityService.Setup(x => x.GetMonthlyMinimalPopularityAndStrength()).Returns(70);

        // Act
        PoliceReportRequest result = _reportService.RequestPoliceReport();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.HasEnoughBalance, Is.True);
        Assert.That(result.IsPlayerPopularWithSecretPolice, Is.True);
        Assert.That(result.HasPoliceEnoughStrength, Is.True);
        Assert.That(result.PolicePopularity, Is.EqualTo(80));
        Assert.That(result.PoliceStrength, Is.EqualTo(90));
    }

    [Test]
    public void GetPoliceReport_ReturnsValidReport()
    {
        // Arrange
        Group[] groups = [
            new Group(GroupType.Army, 60, 80, "Army", "Army"),
            new Group(GroupType.Landowners, 70, 90, "Landowners", "Landowners")];
        _mockGroupService.Setup(x => x.GetGroups()).Returns(groups);
        _mockPopularityService.Setup(x => x.GetPlayerStrength()).Returns(150);
        _mockGovernmentService.Setup(x => x.GetMonth()).Returns(3);
        _mockGovernmentService.Setup(x => x.GetMonthlyRevolutionStrength()).Returns(200);

        // Act
        PoliceReport result = _reportService.GetPoliceReport();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Month, Is.EqualTo(3));
        Assert.That(result.Groups.Count, Is.EqualTo(2)); // Assuming 2 groups are returned
        Assert.That(result.PlayerStrength, Is.EqualTo(150));
        Assert.That(result.MonthlyRevolutionStrength, Is.EqualTo(200));
    }

    [Test]
    public void IsPlayerPopularWithSecretPolice_ReturnsTrueWhenPopular()
    {
        // Arrange
        _mockGroupService.Setup(x => x.GetPopularityByGroupType(GroupType.SecretPolice)).Returns(90);
        _mockPopularityService.Setup(x => x.GetMonthlyMinimalPopularityAndStrength()).Returns(80);

        // Act
        bool result = _reportService.IsPlayerPopularWithSecretPolice();

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void HasPoliceEnoughStrength_ReturnsTrueWhenEnoughStrength()
    {
        // Arrange
        _mockGroupService.Setup(x => x.GetStrengthByGroupType(GroupType.SecretPolice)).Returns(100);
        _mockPopularityService.Setup(x => x.GetMonthlyMinimalPopularityAndStrength()).Returns(80);

        // Act
        bool result = _reportService.HasPoliceEnoughStrength();

        // Assert
        Assert.That(result, Is.True);
    }

    [TestCase(4, 4)]
    [TestCase(2, 4)]
    public void IsPlayerPopularWithSecretPolice_ReturnsFalseWhenAtOrBelowMinimalThreshold(int popularity, int minimalThreshold)
    {
        // Arrange
        _mockGroupService.Setup(x => x.GetPopularityByGroupType(GroupType.SecretPolice)).Returns(popularity);
        _mockPopularityService.Setup(x => x.GetMonthlyMinimalPopularityAndStrength()).Returns(minimalThreshold);

        // Act
        bool result = _reportService.IsPlayerPopularWithSecretPolice();

        // Assert
        Assert.That(result, Is.False);
    }

    [TestCase(4, 4)]
    [TestCase(1, 4)]
    public void HasPoliceEnoughStrength_ReturnsFalseWhenAtOrBelowMinimalThreshold(int strength, int minimalThreshold)
    {
        // Arrange
        _mockGroupService.Setup(x => x.GetStrengthByGroupType(GroupType.SecretPolice)).Returns(strength);
        _mockPopularityService.Setup(x => x.GetMonthlyMinimalPopularityAndStrength()).Returns(minimalThreshold);

        // Act
        bool result = _reportService.HasPoliceEnoughStrength();

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void RequestPoliceReport_WhenTreasuryDepletedAndPoliceUnpopularAndWeak_ReturnsFalseFlags()
    {
        // Arrange
        _mockAccountService.Setup(x => x.GetTreasuryBalance()).Returns(0);
        _mockGroupService.Setup(x => x.GetPopularityByGroupType(GroupType.SecretPolice)).Returns(3);
        _mockGroupService.Setup(x => x.GetStrengthByGroupType(GroupType.SecretPolice)).Returns(2);
        _mockPopularityService.Setup(x => x.GetMonthlyMinimalPopularityAndStrength()).Returns(4);

        // Act
        PoliceReportRequest result = _reportService.RequestPoliceReport();

        // Assert
        Assert.That(result.HasEnoughBalance, Is.False);
        Assert.That(result.IsPlayerPopularWithSecretPolice, Is.False);
        Assert.That(result.HasPoliceEnoughStrength, Is.False);
        Assert.That(result.PolicePopularity, Is.EqualTo(3));
        Assert.That(result.PoliceStrength, Is.EqualTo(2));
    }
}