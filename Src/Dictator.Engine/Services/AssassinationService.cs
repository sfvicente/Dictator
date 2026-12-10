using Dictator.Core.Models;

namespace Dictator.Core.Services;

/// <summary>
///     Provides functionality related to the player assassination mechanic.
/// </summary>
public interface IAssassinationService
{
    /// <summary>
    ///     Determines if an assassination attempt on the player should happen by one of the following groups: army, 
    ///     peasants or landowners, the only groups that can plot one.
    /// </summary>
    /// <returns>A tuple: (shouldHappen, assassinGroupType)</returns>
    (bool shouldHappen, GroupType? assassinGroupType) ShouldAssassinationAttemptHappen();

    /// <summary>
    ///     Determines if an assassination attempt on the player is successful.
    /// </summary>
    /// <returns><c>true</c> if the assassination attempt is successful; otherwise, <c>false</c>.</returns>
    bool IsAssassinationSuccessful();

    /// <summary>
    ///     Gets the display name of the group behind an assassination attempt.
    /// </summary>
    /// <param name="groupType">The type of the assassin's group.</param>
    /// <returns>The group's full name, such as "The ARMY".</returns>
    string GetAssassinationGroupName(GroupType groupType);
}

/// <summary>
///     Provides functionality related to the player assassination mechanic.
/// </summary>
public class AssassinationService : IAssassinationService
{
    private readonly IRandomService _randomService;
    private readonly IGroupService _groupService;
    private readonly IStatsService _statsService;

    public AssassinationService(
        IRandomService randomService,
        IGroupService groupService,
        IStatsService statsService)
    {
        _randomService = randomService;
        _groupService = groupService;
        _statsService = statsService;
    }

    /// <summary>
    ///     Determines if an assassination attempt on the player should happen by one of the following groups: army, 
    ///     peasants or landowners, the only groups that can plot one.
    /// </summary>
    /// <returns>A tuple: (shouldHappen, assassinGroupType)</returns>
    public (bool shouldHappen, GroupType? assassinGroupType) ShouldAssassinationAttemptHappen()
    {
        int number = _randomService.Next(3);
        Group[] groups = _groupService.GetGroups();

        // Pick the army, peasants or landowners at random: PlotService never sets any other group to assassination
        if (groups[number].Status == GroupStatus.Assassination)
        {
            return (true, groups[number].Type);
        }

        return (false, null);
    }

    /// <summary>
    ///     Determines if an assassination attempt on the player is successful.
    /// </summary>
    /// <returns><c>true</c> if the assassination attempt is successful; otherwise, <c>false</c>.</returns>
    public bool IsAssassinationSuccessful()
    {
        int number = _randomService.Next(0, 2);

        if (_groupService.DoesMainPopulationHatePlayer() ||
            _statsService.DoesPoliceHatePlayer() ||
            _statsService.IsPoliceUnableToProtectPlayer() ||
            number == 0) // Player is just unlucky

        {
            return true;
        }

        return false;
    }

    public string GetAssassinationGroupName(GroupType groupType)
    {
        string groupName = _groupService.GetGroupByType(groupType).Name;

        return groupName;
    }
}
