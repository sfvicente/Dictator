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

        Assert.That(groups.Length, Is.EqualTo(8));
        NUnit.Framework.Assert.That(groups.Select(g => g.Type), Is.EquivalentTo(System.Enum.GetValues<GroupType>()));
    }

    [Test]
    public void CreateAudiences_Returns24PetitionsWithWellFormedChangeStrings()
    {
        Audience[] audiences = _provider.CreateAudiences();

        Assert.That(audiences.Length, Is.EqualTo(24));
        AssertWellFormed(audiences);
        Assert.That(audiences.Any(a => a.HasBeenUsed), Is.False);
    }

    [Test]
    public void CreateDecisions_Returns19DecisionsCoveringEveryDecisionType()
    {
        Decision[] decisions = _provider.CreateDecisions();

        Assert.That(decisions.Length, Is.EqualTo(19));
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
            Assert.That(decisions.Count(d => d.DecisionSubType == subType), Is.EqualTo(1), subType.ToString());
        }
    }

    [Test]
    public void CreateNews_Returns6NewsflashesWithWellFormedChangeStrings()
    {
        News[] news = _provider.CreateNews();

        Assert.That(news.Length, Is.EqualTo(6));
        AssertWellFormed(news);
    }

    [Test]
    public void Create_ReturnsFreshInstancesOnEveryCall()
    {
        Audience[] first = _provider.CreateAudiences();
        first[0].HasBeenUsed = true;

        Audience[] second = _provider.CreateAudiences();

        Assert.That(second[0], Is.Not.SameAs(first[0]));
        Assert.That(second[0].HasBeenUsed, Is.False);
    }

    private static void AssertWellFormed(GameAction[] actions)
    {
        foreach (GameAction action in actions)
        {
            Assert.That(action.GroupPopularityChanges.Length, Is.EqualTo(8), action.Text);
            Assert.That(action.GroupStrengthChanges.Length, Is.EqualTo(6), action.Text);
            Assert.That(action.Text.Length, Is.EqualTo(32), action.Text);
        }
    }
}
