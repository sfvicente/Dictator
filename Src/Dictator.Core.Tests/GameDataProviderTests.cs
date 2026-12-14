using System.Linq;
using Dictator.Core.Models;

namespace Dictator.Core.Tests;

[TestFixture]
public class GameDataProviderTests
{
    private GameDataProvider _provider = null!;

    [SetUp]
    public void SetUp()
    {
        _provider = new GameDataProvider();
    }

    [Test]
    public void CreateGroups_ReturnsEightGroupsOneForEachGroupType()
    {
        Group[] groups = _provider.CreateGroups();

        Assert.AreEqual(8, groups.Length);
        NUnit.Framework.Assert.That(groups.Select(g => g.Type), Is.EquivalentTo(System.Enum.GetValues<GroupType>()));
    }

    [Test]
    public void CreateAudiences_Returns24PetitionsWithWellFormedChangeStrings()
    {
        Audience[] audiences = _provider.CreateAudiences();

        Assert.AreEqual(24, audiences.Length);
        AssertWellFormed(audiences);
        Assert.IsFalse(audiences.Any(a => a.HasBeenUsed));
    }

    [Test]
    public void CreateDecisions_Returns19DecisionsCoveringEveryDecisionType()
    {
        Decision[] decisions = _provider.CreateDecisions();

        Assert.AreEqual(19, decisions.Length);
        AssertWellFormed(decisions);
        NUnit.Framework.Assert.That(
            decisions.Select(d => d.Type).Distinct(),
            Is.EquivalentTo(System.Enum.GetValues<DecisionType>().Where(t => t != DecisionType.None)));
    }

    [Test]
    public void CreateDecisions_ContainsEachSpecialDecisionExactlyOnce()
    {
        Decision[] decisions = _provider.CreateDecisions();

        foreach (DecisionSubType subType in new[]
        {
            DecisionSubType.IncreaseBodyGuard,
            DecisionSubType.PurchaseHelicopter,
            DecisionSubType.TransferToSwissAccount,
            DecisionSubType.AskForRussianLoan,
            DecisionSubType.AskForAmericanLoan
        })
        {
            Assert.AreEqual(1, decisions.Count(d => d.DecisionSubType == subType), subType.ToString());
        }
    }

    [Test]
    public void CreateNews_Returns6NewsflashesWithWellFormedChangeStrings()
    {
        News[] news = _provider.CreateNews();

        Assert.AreEqual(6, news.Length);
        AssertWellFormed(news);
    }

    [Test]
    public void Create_ReturnsFreshInstancesOnEveryCall()
    {
        Audience[] first = _provider.CreateAudiences();
        first[0].HasBeenUsed = true;

        Audience[] second = _provider.CreateAudiences();

        Assert.AreNotSame(first[0], second[0]);
        Assert.IsFalse(second[0].HasBeenUsed);
    }

    private static void AssertWellFormed(GameAction[] actions)
    {
        foreach (GameAction action in actions)
        {
            Assert.AreEqual(8, action.GroupPopularityChanges.Length, action.Text);
            Assert.AreEqual(6, action.GroupStrengthChanges.Length, action.Text);
            Assert.AreEqual(32, action.Text.Length, action.Text);
        }
    }
}
