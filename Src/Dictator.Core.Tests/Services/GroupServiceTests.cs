using Dictator.Core.Models;
using Dictator.Core.Services;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class GroupServiceTests
{
    private GameState _gameState = null!;
    private GroupService _groupService = null!;

    [SetUp]
    public void Setup()
    {
        _gameState = new GameState();
        _groupService = new GroupService(_gameState);
    }

    [Test]
    public void IncreasePopularityDoesNotExceedMaximumAllowed()
    {
        // Act
        _groupService.IncreasePopularity(GroupType.Army, 10);

        // Assert
        Assert.That(_groupService.GetPopularityByGroupType(GroupType.Army), Is.EqualTo(9));
    }

    [Test]
    public void DecreasePopularityDoesNotLowerPopularityBelowZero()
    {
        // Act
        _groupService.DecreasePopularity(GroupType.Army, 20);

        // Assert
        Assert.That(_groupService.GetPopularityByGroupType(GroupType.Army), Is.EqualTo(0));
    }

    [Test]
    public void ApplyPopularityChange_AppliesEncodedOffsetsAndClampsWithinBounds()
    {
        // 'Q' is +4 (7 + 4 -> clamped to 9), 'I' is -4 (7 - 4 = 3), 'M' is 0
        _groupService.ApplyPopularityChange("QIMMMMMM");

        Assert.That(_groupService.GetPopularityByGroupType(GroupType.Army), Is.EqualTo(9));
        Assert.That(_groupService.GetPopularityByGroupType(GroupType.Peasants), Is.EqualTo(3));
        Assert.That(_groupService.GetPopularityByGroupType(GroupType.Landowners), Is.EqualTo(7));
    }

    [Test]
    public void ApplyStrengthChange_AppliesEncodedOffsetsAndClampsWithinBounds()
    {
        // 'P' is +3 (6 + 3 = 9), 'K' is -2 (6 - 2 = 4), 'M' is 0
        _groupService.ApplyStrengthChange("PKMMMM");

        Assert.That(_groupService.GetStrengthByGroupType(GroupType.Army), Is.EqualTo(9));
        Assert.That(_groupService.GetStrengthByGroupType(GroupType.Peasants), Is.EqualTo(4));
        Assert.That(_groupService.GetStrengthByGroupType(GroupType.Landowners), Is.EqualTo(6));
    }

    [Test]
    public void DoesMainPopulationHatePlayer_ReturnsTrueOnlyWhenAllThreePlotAssassination()
    {
        Assert.That(_groupService.DoesMainPopulationHatePlayer(), Is.False);

        _groupService.GetGroupByType(GroupType.Army).Status = GroupStatus.Assassination;
        _groupService.GetGroupByType(GroupType.Peasants).Status = GroupStatus.Assassination;
        Assert.That(_groupService.DoesMainPopulationHatePlayer(), Is.False);

        _groupService.GetGroupByType(GroupType.Landowners).Status = GroupStatus.Assassination;
        Assert.That(_groupService.DoesMainPopulationHatePlayer(), Is.True);
    }

    [Test]
    public void ResetStatusAndAllies_ClearsMainPopulationStatusAndAllies()
    {
        Group army = _groupService.GetGroupByType(GroupType.Army);
        army.Status = GroupStatus.Revolution;
        army.Ally = _groupService.GetGroupByType(GroupType.Guerillas);

        _groupService.ResetStatusAndAllies();

        Assert.That(army.Status, Is.EqualTo(GroupStatus.Default));
        Assert.That(army.Ally, Is.Null);
    }

    [Test]
    public void GetGroupNameByIndex_WithValidAndInvalidIndices_BehavesAsExpected()
    {
        Assert.That(_groupService.GetGroupNameByIndex(0), Is.EqualTo("The ARMY"));
        Assert.That(_groupService.GetGroupNameByIndex(7), Is.EqualTo("The AMERICANS"));

        Assert.Throws<System.ArgumentOutOfRangeException>(() => _groupService.GetGroupNameByIndex(-1));
        Assert.Throws<System.ArgumentOutOfRangeException>(() => _groupService.GetGroupNameByIndex(8));
    }

    [Test]
    public void GetGroupById_WithValidAndInvalidIds_BehavesAsExpected()
    {
        Assert.That(_groupService.GetGroupById(1).Type, Is.EqualTo(GroupType.Army));
        Assert.That(_groupService.GetGroupById(8).Type, Is.EqualTo(GroupType.Americans));

        Assert.Throws<System.ArgumentOutOfRangeException>(() => _groupService.GetGroupById(0));
        Assert.Throws<System.ArgumentOutOfRangeException>(() => _groupService.GetGroupById(9));
    }

    [Test]
    public void GetGroupTypeByCountry_MapsLenderCountryOrThrowsOnInvalidEnum()
    {
        Assert.That(_groupService.GetGroupTypeByCountry(LenderCountry.America), Is.EqualTo(GroupType.Americans));
        Assert.That(_groupService.GetGroupTypeByCountry(LenderCountry.Russia), Is.EqualTo(GroupType.Russians));
        Assert.Throws<System.ComponentModel.InvalidEnumArgumentException>(() =>
            _groupService.GetGroupTypeByCountry((LenderCountry)99));
    }

    [Test]
    public void DecreaseStrength_DecrementsUntilZeroAndDoesNotGoNegative()
    {
        _groupService.SetStrength(GroupType.Army, 1);

        _groupService.DecreaseStrength(GroupType.Army);
        Assert.That(_groupService.GetStrengthByGroupType(GroupType.Army), Is.EqualTo(0));

        _groupService.DecreaseStrength(GroupType.Army);
        Assert.That(_groupService.GetStrengthByGroupType(GroupType.Army), Is.EqualTo(0));
    }
}
