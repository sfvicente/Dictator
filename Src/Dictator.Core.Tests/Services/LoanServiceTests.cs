using Dictator.Core.Services;
using Dictator.Core.Models;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class LoanServiceTests
{
    private Mock<IRandomService> _randomMock = null!;
    private Mock<IStateManagementService> _stateManagementServiceMock = null!;
    private Mock<IStatsService> _statsServiceMock = null!;
    private Mock<IGovernmentService> _governmentMock = null!;
    private Mock<IGroupService> _groupServiceMock = null!;
    private Mock<IAccountService> _accountServiceMock = null!;
    private LoanService _loanService = null!;

    [SetUp]
    public void Setup()
    {
        _randomMock = new Mock<IRandomService>();
        _stateManagementServiceMock = new Mock<IStateManagementService>();
        _statsServiceMock = new Mock<IStatsService>();
        _governmentMock = new Mock<IGovernmentService>();
        _groupServiceMock = new Mock<IGroupService>();
        _accountServiceMock = new Mock<IAccountService>();

        _loanService = new LoanService(
            _randomMock.Object,
            _stateManagementServiceMock.Object,
            _accountServiceMock.Object,
            _groupServiceMock.Object,
            _statsServiceMock.Object,
            _governmentMock.Object);
    }

    [Test]
    public void AskForLoan_TooEarly_ReturnsRefusalTooEarly()
    {
        // Arrange
        _randomMock
            .Setup(r => r.Next(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(0); // Simulate too early condition
        _governmentMock
            .Setup(g => g.GetMonth())
            .Returns(1); // Assume it's the first month

        // Act
        var result = _loanService.AskForLoan(LenderCountry.America);

        // Assert
        Assert.That(result.IsAccepted, Is.False);
        Assert.That(result.RefusalType, Is.EqualTo(LoanApplicationRefusalType.TooEarly));
    }

    [Test]
    public void AskForLoan_WhenPreviousLoanExists_ReturnsRefusalAlreadyUsed()
    {
        // Arrange
        LenderCountry lenderCountry = LenderCountry.America;

        _randomMock
            .Setup(r => r.Next(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(1);
        _governmentMock
            .Setup(g => g.GetMonth())
            .Returns(10);
        _stateManagementServiceMock
            .Setup(s => s.HasLoanBeenGranted(lenderCountry))
            .Returns(true);

        // Act
        var result = _loanService.AskForLoan(lenderCountry);

        // Assert
        Assert.That(result.IsAccepted, Is.False);
        Assert.That(result.RefusalType, Is.EqualTo(LoanApplicationRefusalType.AlreadyUsed));
    }

    [Test]
    public void AskForLoan_WhenGroupNotPopularEnough_ReturnsRefusalNotPopularEnough()
    {
        // Arrange
        _randomMock
            .Setup(r => r.Next(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(1);
        _governmentMock
            .Setup(g => g.GetMonth())
            .Returns(10);
        _statsServiceMock
            .Setup(g => g.GetMonthlyMinimalPopularityAndStrength())
            .Returns(10);
        _groupServiceMock
            .Setup(g => g.GetGroupTypeByCountry(It.IsAny<LenderCountry>()))
            .Returns(GroupType.Americans);
        _groupServiceMock
            .Setup(g => g.GetGroupByType(It.IsAny<GroupType>()))
            .Returns(new Group(GroupType.Americans, 1, 1, string.Empty, string.Empty) { Popularity = 1 });

        // Act
        var result = _loanService.AskForLoan(LenderCountry.America);

        // Assert
        Assert.That(result.IsAccepted, Is.False);
        Assert.That(result.RefusalType, Is.EqualTo(LoanApplicationRefusalType.NotPopularEnough));
    }

    [Test]
    public void AskForLoan_WhenEligible_ReturnsAcceptedAndUpdatesTreasuryAndState()
    {
        // Arrange
        var lenderCountry = LenderCountry.America;
        _randomMock.Setup(r => r.Next(0, 5)).Returns(0);
        _randomMock.Setup(r => r.Next(0, 200)).Returns(50);
        _governmentMock.Setup(g => g.GetMonth()).Returns(5);
        _stateManagementServiceMock.Setup(s => s.HasLoanBeenGranted(lenderCountry)).Returns(false);
        _statsServiceMock.Setup(s => s.GetMonthlyMinimalPopularityAndStrength()).Returns(3);
        _groupServiceMock.Setup(g => g.GetGroupTypeByCountry(lenderCountry)).Returns(GroupType.Americans);
        _groupServiceMock.Setup(g => g.GetGroupByType(GroupType.Americans))
            .Returns(new Group(GroupType.Americans, 7, 0, "The AMERICANS", "AMERICANS "));

        // Act
        var result = _loanService.AskForLoan(lenderCountry);

        // Assert
        Assert.That(result.IsAccepted, Is.True);
        Assert.That(result.RefusalType, Is.EqualTo(LoanApplicationRefusalType.None));
        Assert.That(result.Amount, Is.EqualTo(7 * 30 + 50));
        _accountServiceMock.Verify(a => a.ChangeTreasuryBalance(260), Times.Once);
        _stateManagementServiceMock.Verify(s => s.SetLoanHasBeenGranted(lenderCountry), Times.Once);
    }
}