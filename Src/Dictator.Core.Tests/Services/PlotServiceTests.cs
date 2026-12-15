using System.Linq;
using Dictator.Core.Services;
using Dictator.Core.Models;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class PlotServiceTests
{
    private Mock<IGroupService> _groupServiceMock = null!;
    private Mock<IStatsService> _statsServiceMock = null!;
    private Mock<IGovernmentService> _governmentServiceMock = null!;
    private PlotService _plotService = null!;

    [SetUp]
    public void SetUp()
    {
        _groupServiceMock = new Mock<IGroupService>();
        _statsServiceMock = new Mock<IStatsService>();
        _governmentServiceMock = new Mock<IGovernmentService>();

        _plotService = new PlotService(_groupServiceMock.Object, _statsServiceMock.Object, _governmentServiceMock.Object);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void Plot_InTheFirstTwoMonths_DoesNotPlot(int month)
    {
        // Arrange
        ArrangeMonth(month);
        Group[] groups = ArrangeContentGroups();
        MakeUnhappy(groups[(int)GroupType.Army], strength: 9);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(groups[(int)GroupType.Army].Status, Is.EqualTo(GroupStatus.Default));
        _groupServiceMock.Verify(g => g.ResetStatusAndAllies(), Times.Never);
    }

    [Test]
    public void Plot_FromTheThirdMonth_Plots()
    {
        // Arrange
        ArrangeMonth(3);
        Group[] groups = ArrangeContentGroups();
        MakeUnhappy(groups[(int)GroupType.Army], strength: 9);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(groups[(int)GroupType.Army].Status, Is.EqualTo(GroupStatus.Assassination));
    }

    [TestCase(6)]
    [TestCase(7)]
    public void Plot_DuringThePlotBonusAfterACrushedRevolution_DoesNotPlot(int month)
    {
        // Arrange: crushing a revolution in month 6 sets the plot bonus to month 8.
        ArrangeMonth(month, plotBonus: 8);
        Group[] groups = ArrangeContentGroups();
        MakeUnhappy(groups[(int)GroupType.Army], strength: 9);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(groups[(int)GroupType.Army].Status, Is.EqualTo(GroupStatus.Default));
        _groupServiceMock.Verify(g => g.ResetStatusAndAllies(), Times.Never);
    }

    [Test]
    public void Plot_WhenThePlotBonusEnds_PlotsAgain()
    {
        // Arrange
        ArrangeMonth(8, plotBonus: 8);
        Group[] groups = ArrangeContentGroups();
        MakeUnhappy(groups[(int)GroupType.Army], strength: 9);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(groups[(int)GroupType.Army].Status, Is.EqualTo(GroupStatus.Assassination));
        _groupServiceMock.Verify(g => g.ResetStatusAndAllies(), Times.Once);
    }

    [Test]
    public void Plot_WhenAbove2ndMonth_ShouldExecutePlotLogic()
    {
        // Arrange
        var groups = new Group[]
        {
            new Group(GroupType.Army, 30, 10, string.Empty, string.Empty),
            new Group(GroupType.Peasants, 20, 10, string.Empty, string.Empty),
            new Group(GroupType.Landowners, 15, 10, string.Empty, string.Empty),
            new Group(GroupType.SecretPolice, 5, 10, string.Empty, string.Empty),
            new Group(GroupType.Americans, 10, 10, string.Empty, string.Empty),
            new Group(GroupType.Russians, 25, 10, string.Empty, string.Empty)
        };

        _governmentServiceMock
                .Setup(g => g.GetMonth())
                .Returns(3);
        _governmentServiceMock
            .Setup(g => g.GetPlotBonus())
            .Returns(0);
        _groupServiceMock
            .Setup(g => g.GetGroups())
            .Returns(groups);
        _statsServiceMock
            .Setup(s => s.GetMonthlyMinimalPopularityAndStrength())
            .Returns(2);
        _governmentServiceMock
            .Setup(g => g.GetMonthlyRevolutionStrength())
            .Returns(10);

        // Act
        _plotService.Plot();

        // Assert
        _groupServiceMock.Verify(g => g.ResetStatusAndAllies(), Times.Once);
    }

    [Test]
    public void Plot_WhenInternalPlotLogicExecuted_ShouldSetGroupStatusCorrectly()
    {
        // Arrange
        _governmentServiceMock
            .Setup(g => g.GetMonth())
            .Returns(3);
        _governmentServiceMock
            .Setup(g => g.GetPlotBonus())
            .Returns(0);

        var groups = new Group[]
        {
            new Group(GroupType.Army, 1, 2, string.Empty, string.Empty),
            new Group(GroupType.Peasants, 2, 3, string.Empty, string.Empty),
            new Group(GroupType.Landowners, 3, 4, string.Empty, string.Empty),
            new Group(GroupType.Guerillas, 5, 10, string.Empty, string.Empty),
            new Group(GroupType.Leftotans, 10, 10, string.Empty, string.Empty),
            new Group(GroupType.SecretPolice, 25, 10, string.Empty, string.Empty)

        };

        _groupServiceMock
            .Setup(g => g.GetGroups())
            .Returns(groups);
        _statsServiceMock.Setup(s => s.GetMonthlyMinimalPopularityAndStrength())
            .Returns(2);
        _governmentServiceMock
            .Setup(g => g.GetMonthlyRevolutionStrength())
            .Returns(10);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(groups[0].Status, Is.EqualTo(GroupStatus.Assassination));
        Assert.That(groups[1].Status, Is.EqualTo(GroupStatus.Assassination));
        Assert.That(groups[2].Status, Is.EqualTo(GroupStatus.Default));
    }

    [Test]
    public void Plot_WhenUnpopularGroupsHaveEnoughCombinedStrength_SetsRevolutionStatusAndAlly()
    {
        // Arrange
        _governmentServiceMock.Setup(g => g.GetMonth()).Returns(4);
        _governmentServiceMock.Setup(g => g.GetPlotBonus()).Returns(0);
        _statsServiceMock.Setup(s => s.GetMonthlyMinimalPopularityAndStrength()).Returns(3);
        _governmentServiceMock.Setup(g => g.GetMonthlyRevolutionStrength()).Returns(10);

        var groups = new Group[]
        {
            new Group(GroupType.Army, 2, 6, "The ARMY", "   ARMY   "),
            new Group(GroupType.Peasants, 8, 6, "The PEASANTS", " PEASANTS "),
            new Group(GroupType.Landowners, 8, 6, "The LANDOWNERS", "LANDOWNERS"),
            new Group(GroupType.Guerillas, 0, 5, "The GUERILLAS", "GUERILLAS "),
            new Group(GroupType.Leftotans, 7, 6, "The LEFTOTANS", "LEFTOTANS "),
            new Group(GroupType.SecretPolice, 7, 6, "The SECRET POLICE", " S.POLICE ")
        };
        _groupServiceMock.Setup(g => g.GetGroups()).Returns(groups);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(groups[0].Status, Is.EqualTo(GroupStatus.Revolution));
        Assert.That(groups[0].Ally, Is.EqualTo(groups[3]));
    }

    [Test]
    public void Plot_WhenCombinedStrengthExactlyReachesTheThreshold_StartsARevolution()
    {
        // Arrange
        ArrangeMonth(4, revolutionStrength: 10);
        Group[] groups = ArrangeContentGroups();
        Group army = groups[(int)GroupType.Army];
        Group guerillas = groups[(int)GroupType.Guerillas];
        MakeUnhappy(army, strength: 5);
        MakeUnhappy(guerillas, strength: 5);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(army.Status, Is.EqualTo(GroupStatus.Revolution));
        Assert.That(army.Ally, Is.SameAs(guerillas));
    }

    [Test]
    public void Plot_WhenSeveralAlliesQualify_PicksTheFirstInGroupOrder()
    {
        // Arrange
        ArrangeMonth(4, revolutionStrength: 10);
        Group[] groups = ArrangeContentGroups();
        Group army = groups[(int)GroupType.Army];
        MakeUnhappy(army, strength: 5);
        MakeUnhappy(groups[(int)GroupType.Leftotans], strength: 6);
        MakeUnhappy(groups[(int)GroupType.SecretPolice], strength: 9);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(army.Ally, Is.SameAs(groups[(int)GroupType.Leftotans]));
    }

    [Test]
    public void Plot_IgnoresHappyGroupsAsAllies()
    {
        // Arrange: the Leftotans are strong but content, so only the Secret Police can join.
        ArrangeMonth(4, monthlyMinimum: 3, revolutionStrength: 10);
        Group[] groups = ArrangeContentGroups();
        Group army = groups[(int)GroupType.Army];
        MakeUnhappy(army, strength: 5);
        groups[(int)GroupType.Leftotans].Strength = 9;
        MakeUnhappy(groups[(int)GroupType.SecretPolice], strength: 5);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(army.Status, Is.EqualTo(GroupStatus.Revolution));
        Assert.That(army.Ally, Is.SameAs(groups[(int)GroupType.SecretPolice]));
    }

    [Test]
    public void Plot_NeverMakesAGroupItsOwnAlly()
    {
        // Arrange: on its own the army is strong enough, so allying with itself would start a revolution.
        ArrangeMonth(4, revolutionStrength: 10);
        Group[] groups = ArrangeContentGroups();
        Group army = groups[(int)GroupType.Army];
        MakeUnhappy(army, strength: 9);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(army.Status, Is.EqualTo(GroupStatus.Assassination));
        Assert.That(army.Ally, Is.Null);
    }

    [Test]
    public void Plot_NeverAsksTheForeignPowersToJoin()
    {
        // Arrange: only the Russians and Americans are unhappy and strong enough to help.
        ArrangeMonth(4, revolutionStrength: 10);
        Group[] groups = ArrangeContentGroups();
        Group army = groups[(int)GroupType.Army];
        MakeUnhappy(army, strength: 5);
        MakeUnhappy(groups[(int)GroupType.Russians], strength: 9);
        MakeUnhappy(groups[(int)GroupType.Americans], strength: 9);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(army.Status, Is.EqualTo(GroupStatus.Assassination));
        Assert.That(army.Ally, Is.Null);
    }

    [TestCase(3, GroupStatus.Assassination)]
    [TestCase(4, GroupStatus.Default)]
    public void Plot_GroupsPlotOnlyAtOrBelowTheMonthlyMinimumPopularity(int popularity, GroupStatus expectedStatus)
    {
        // Arrange
        ArrangeMonth(4, monthlyMinimum: 3);
        Group[] groups = ArrangeContentGroups();
        Group army = groups[(int)GroupType.Army];
        MakeUnhappy(army, strength: 9, popularity: popularity);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(army.Status, Is.EqualTo(expectedStatus));
    }

    [Test]
    public void Plot_OnlyTheArmyPeasantsAndLandownersPlot()
    {
        // Arrange: the other domestic groups are unhappy and strong enough together, but may only join a plot.
        ArrangeMonth(4, revolutionStrength: 10);
        Group[] groups = ArrangeContentGroups();
        MakeUnhappy(groups[(int)GroupType.Guerillas], strength: 9);
        MakeUnhappy(groups[(int)GroupType.Leftotans], strength: 9);
        MakeUnhappy(groups[(int)GroupType.SecretPolice], strength: 9);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(groups.Select(g => g.Status), Is.All.EqualTo(GroupStatus.Default));
    }

    [Test]
    public void Plot_WhenNoAllyIsStrongEnough_PlansAnAssassination()
    {
        // Arrange: together they are one point short of the revolution strength.
        ArrangeMonth(4, revolutionStrength: 10);
        Group[] groups = ArrangeContentGroups();
        Group landowners = groups[(int)GroupType.Landowners];
        MakeUnhappy(landowners, strength: 5);
        MakeUnhappy(groups[(int)GroupType.Guerillas], strength: 4);

        // Act
        _plotService.Plot();

        // Assert
        Assert.That(landowners.Status, Is.EqualTo(GroupStatus.Assassination));
        Assert.That(landowners.Ally, Is.Null);
    }

    /// <summary>
    ///     Sets up the month being plotted: its number, the end of any plot bonus, the monthly minimum popularity
    ///     (a group at or below it is unhappy) and the combined strength a revolution needs.
    /// </summary>
    private void ArrangeMonth(int month, int plotBonus = 0, int monthlyMinimum = 3, int revolutionStrength = 10)
    {
        _governmentServiceMock.Setup(g => g.GetMonth()).Returns(month);
        _governmentServiceMock.Setup(g => g.GetPlotBonus()).Returns(plotBonus);
        _statsServiceMock.Setup(s => s.GetMonthlyMinimalPopularityAndStrength()).Returns(monthlyMinimum);
        _governmentServiceMock.Setup(g => g.GetMonthlyRevolutionStrength()).Returns(revolutionStrength);
    }

    /// <summary>
    ///     Creates the game's eight groups, all happy (popularity 9) and powerless (strength 0), so each test only
    ///     changes the groups it is about.
    /// </summary>
    private Group[] ArrangeContentGroups()
    {
        Group[] groups =
        [
            new Group(GroupType.Army, 9, 0, "The ARMY", "   ARMY   "),
            new Group(GroupType.Peasants, 9, 0, "The PEASANTS", " PEASANTS "),
            new Group(GroupType.Landowners, 9, 0, "The LANDOWNERS", "LANDOWNERS"),
            new Group(GroupType.Guerillas, 9, 0, "The GUERILLAS", "GUERILLAS "),
            new Group(GroupType.Leftotans, 9, 0, "The LEFTOTANS", "LEFTOTANS "),
            new Group(GroupType.SecretPolice, 9, 0, "The SECRET POLICE", " S.POLICE "),
            new Group(GroupType.Russians, 9, 0, "The RUSSIANS", " RUSSIANS "),
            new Group(GroupType.Americans, 9, 0, "The AMERICANS", "AMERICANS ")
        ];

        _groupServiceMock.Setup(g => g.GetGroups()).Returns(groups);

        return groups;
    }

    private static void MakeUnhappy(Group group, int strength, int popularity = 0)
    {
        group.Popularity = popularity;
        group.Strength = strength;
    }
}
