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

        Assert.That(account.TreasuryBalance, Is.EqualTo(1000));
        Assert.That(account.MonthlyCosts, Is.EqualTo(60));
        Assert.That(account.HasSwissBankAccount, Is.False);
        Assert.That(account.SwissBankAccountBalance, Is.EqualTo(0));

        Assert.That(audiences.Length, Is.EqualTo(24));
        Assert.That(decisions.Length, Is.EqualTo(19));
        Assert.That(news.Length, Is.EqualTo(6));
        Assert.That(_gameState.GetGroups().Length, Is.EqualTo(8));
        Assert.That(_gameState.PlayerStrength, Is.EqualTo(4));
        Assert.That(_gameState.MonthlyMinimalPopularityAndStrength, Is.EqualTo(0));
        Assert.That(_gameState.HasAmericanLoanBeenGranted, Is.False);
        Assert.That(_gameState.HasRussianLoanBeenGranted, Is.False);
        Assert.That(_gameState.GetGovernment().IsPlayerAlive, Is.True);
        Assert.That(_gameState.GetGovernment().Month, Is.EqualTo(0));
        Assert.That(_gameState.GetRevolution().RevolutionaryGroup, Is.Null);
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

        Assert.That(_gameState.GetGovernment(), Is.SameAs(government), "Services hold this instance, so it must be reset in place.");
        Assert.That(government.IsPlayerAlive, Is.True);
        Assert.That(government.HasHelicopter, Is.False);
        Assert.That(government.Month, Is.EqualTo(0));
        Assert.That(government.PlotBonus, Is.EqualTo(0));
        Assert.That(government.MonthlyRevolutionStrength, Is.EqualTo(10));
        Assert.That(government.HighScore, Is.EqualTo(120), "The high score of the session must survive a new game.");
        Assert.That(_gameState.PlayerStrength, Is.EqualTo(4));
        Assert.That(_gameState.MonthlyMinimalPopularityAndStrength, Is.EqualTo(0));
        Assert.That(_gameState.HasAmericanLoanBeenGranted, Is.False);
        Assert.That(_gameState.HasRussianLoanBeenGranted, Is.False);
    }

    [Test]
    public void Initialise_ResetsUsedFlagsOnAllCatalogs()
    {
        _gameState.GetAudiences()[0].HasBeenUsed = true;
        _gameState.GetDecisions()[0].HasBeenUsed = true;
        _gameState.GetNews()[0].HasBeenUsed = true;

        _gameState.Initialise();

        Assert.That(_gameState.GetAudiences().Any(a => a.HasBeenUsed), Is.False);
        Assert.That(_gameState.GetDecisions().Any(d => d.HasBeenUsed), Is.False);
        Assert.That(_gameState.GetNews().Any(n => n.HasBeenUsed), Is.False);
    }
}
