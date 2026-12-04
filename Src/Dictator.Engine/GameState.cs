using Dictator.Core.Configuration;
using Dictator.Core.Models;

namespace Dictator.Core;

public interface IGameState
{
    void Initialise();
    Account GetAccount();
    IGovernment GetGovernment();
    IRevolution GetRevolution();
    Group[] GetGroups();
    Audience[] GetAudiences();
    Decision[] GetDecisions();
    News[] GetNews();
    int PlayerStrength { get; set; }
    int MonthlyMinimalPopularityAndStrength { get; set; }
    bool HasAmericanLoanBeenGranted { get; set; }
    bool HasRussianLoanBeenGranted { get; set; }
}

public class GameState : IGameState
{
    private readonly IAccountSettings _accountSettings;
    private readonly IGameDataProvider _gameDataProvider;

    public Account Account { get; set; } = new();
    public IGovernment Government { get; set; } = new Government();
    public IRevolution Revolution { get; set; } = new Revolution();
    public Group[] Groups { get; set; } = [];
    public Audience[] Audiences { get; set; } = [];
    public Decision[] Decisions { get; set; } = [];
    public News[] News { get; set; } = [];
    public int PlayerStrength { get; set; } = 4;
    public int MonthlyMinimalPopularityAndStrength { get; set; }
    public bool HasAmericanLoanBeenGranted { get; set; }
    public bool HasRussianLoanBeenGranted { get; set; }

    public GameState()
        : this(new AccountSettings(), new GameDataProvider())
    {
    }

    public GameState(IAccountSettings accountSettings)
        : this(accountSettings, new GameDataProvider())
    {
    }

    public GameState(IAccountSettings accountSettings, IGameDataProvider gameDataProvider)
    {
        _accountSettings = accountSettings;
        _gameDataProvider = gameDataProvider;
        Initialise();
    }

    public void Initialise()
    {
        Account.TreasuryBalance = _accountSettings.InitialTreasuryBalance;
        Account.MonthlyCosts = _accountSettings.InitialMonthlyCosts;
        Account.HasSwissBankAccount = _accountSettings.HasSwissBankAccount;
        Account.SwissBankAccountBalance = _accountSettings.InitialSwissBankAccountBalance;
        Government.IsPlayerAlive = true;
        Government.HasHelicopter = false;
        Government.Month = 0;
        Government.PlotBonus = 0;
        Government.MonthlyRevolutionStrength = 10;
        Revolution.PlayerAlly = null;
        Revolution.RevolutionaryGroup = null;
        Revolution.PlayerStrength = 0;
        Revolution.RevolutionStrength = 0;
        PlayerStrength = 4;
        MonthlyMinimalPopularityAndStrength = 0;
        HasAmericanLoanBeenGranted = false;
        HasRussianLoanBeenGranted = false;
        Groups = _gameDataProvider.CreateGroups();
        Audiences = _gameDataProvider.CreateAudiences();
        Decisions = _gameDataProvider.CreateDecisions();
        News = _gameDataProvider.CreateNews();
    }

    public Account GetAccount()
    {
        return Account;
    }

    public IGovernment GetGovernment()
    {
        return Government;
    }

    public IRevolution GetRevolution()
    {
        return Revolution;
    }

    public Group[] GetGroups()
    {
        return Groups;
    }

    public Audience[] GetAudiences()
    {
        return Audiences;
    }

    public Decision[] GetDecisions()
    {
        return Decisions;
    }

    public News[] GetNews()
    {
        return News;
    }

}

