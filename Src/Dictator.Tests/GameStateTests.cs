using System.Linq;
using Dictator.Core.Configuration;
using Dictator.Core.Models;

namespace Dictator.Core.Tests;

[TestFixture]
public class GameStateTests
{
    private GameState _gameState = null!;

    [SetUp]
    public void SetUp()
    {
        _gameState = new GameState(new AccountSettings());
    }

    [Test]
    public void Initialise_PopulatesDefaultAccountAndGameCatalogs()
    {
        Account account = _gameState.GetAccount();
        Audience[] audiences = _gameState.GetAudiences();
        Decision[] decisions = _gameState.GetDecisions();
        News[] news = _gameState.GetNews();

        Assert.AreEqual(1000, account.TreasuryBalance);
        Assert.AreEqual(60, account.MonthlyCosts);
        Assert.IsFalse(account.HasSwissBankAccount);
        Assert.AreEqual(0, account.SwissBankAccountBalance);

        Assert.AreEqual(24, audiences.Length);
        Assert.AreEqual(19, decisions.Length);
        Assert.AreEqual(6, news.Length);
        Assert.AreEqual(8, _gameState.GetGroups().Length);
        Assert.AreEqual(4, _gameState.PlayerStrength);
        Assert.AreEqual(0, _gameState.MonthlyMinimalPopularityAndStrength);
        Assert.IsFalse(_gameState.HasAmericanLoanBeenGranted);
        Assert.IsFalse(_gameState.HasRussianLoanBeenGranted);
        Assert.IsTrue(_gameState.GetGovernment().IsPlayerAlive);
        Assert.AreEqual(0, _gameState.GetGovernment().Month);
        Assert.IsNull(_gameState.GetRevolution().RevolutionaryGroup);
    }

    [Test]
    public void Initialise_ResetsAGameInProgressButKeepsTheSessionHighScore()
    {
        IGovernment government = _gameState.GetGovernment();
        government.HighScore = 120;
        government.IsPlayerAlive = false;
        government.HasHelicopter = true;
        government.Month = 14;
        government.PlotBonus = 16;
        government.MonthlyRevolutionStrength = 12;
        _gameState.PlayerStrength = 9;
        _gameState.MonthlyMinimalPopularityAndStrength = 4;
        _gameState.HasAmericanLoanBeenGranted = true;
        _gameState.HasRussianLoanBeenGranted = true;

        _gameState.Initialise();

        Assert.AreSame(government, _gameState.GetGovernment(), "Services hold this instance, so it must be reset in place.");
        Assert.IsTrue(government.IsPlayerAlive);
        Assert.IsFalse(government.HasHelicopter);
        Assert.AreEqual(0, government.Month);
        Assert.AreEqual(0, government.PlotBonus);
        Assert.AreEqual(10, government.MonthlyRevolutionStrength);
        Assert.AreEqual(120, government.HighScore, "The high score of the session must survive a new game.");
        Assert.AreEqual(4, _gameState.PlayerStrength);
        Assert.AreEqual(0, _gameState.MonthlyMinimalPopularityAndStrength);
        Assert.IsFalse(_gameState.HasAmericanLoanBeenGranted);
        Assert.IsFalse(_gameState.HasRussianLoanBeenGranted);
    }

    [Test]
    public void Initialise_ResetsUsedFlagsOnAllCatalogs()
    {
        _gameState.GetAudiences()[0].HasBeenUsed = true;
        _gameState.GetDecisions()[0].HasBeenUsed = true;
        _gameState.GetNews()[0].HasBeenUsed = true;

        _gameState.Initialise();

        Assert.IsFalse(_gameState.GetAudiences().Any(a => a.HasBeenUsed));
        Assert.IsFalse(_gameState.GetDecisions().Any(d => d.HasBeenUsed));
        Assert.IsFalse(_gameState.GetNews().Any(n => n.HasBeenUsed));
    }
}
