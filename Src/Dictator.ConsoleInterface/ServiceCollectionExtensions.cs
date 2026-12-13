using System;
using Dictator.ConsoleInterface.Assassination;
using Dictator.ConsoleInterface.Common;
using Dictator.ConsoleInterface.Decisions;
using Dictator.ConsoleInterface.Escape;
using Dictator.ConsoleInterface.Events;
using Dictator.ConsoleInterface.Police;
using Dictator.ConsoleInterface.PresidentialDecision;
using Dictator.ConsoleInterface.Revolution;
using Dictator.ConsoleInterface.Start;
using Dictator.ConsoleInterface.Treasury;
using Dictator.ConsoleInterface.War;
using Dictator.Core;
using Dictator.Core.Configuration;
using Dictator.Core.Models;
using Dictator.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Dictator.ConsoleInterface;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDictatorGame(this IServiceCollection services)
    {
        return services
            // Main
            .AddScoped<Game>()
            .AddScoped<IEngine, Engine>()
            .AddScoped<IUserInterface, UserInterface>()
            // Screens
            .AddScoped<IIntroScreen, IntroScreen>()
            .AddScoped<IWelcomeScreen, WelcomeScreen>()
            .AddScoped<ITitleScreen, TitleScreen>()
            .AddScoped<ITreasuryReportScreen, TreasuryReportScreen>()
            .AddScoped<IBankruptcyScreen, BankruptcyScreen>()
            .AddScoped<IPoliceReportRequestDialog, PoliceReportRequestDialog>()
            .AddScoped<IPoliceReportScreen, PoliceReportScreen>()
            .AddScoped<IAudienceScreen, AudienceScreen>()
            .AddScoped<IAudienceDecisionDialog, AudienceDecisionDialog>()
            .AddScoped<IAdviceRequestDialog, AdviceRequestDialog>()
            .AddScoped<IAdviceScreen, AdviceScreen>()
            .AddScoped<INewsflashScreen, NewsflashScreen>()
            .AddScoped<IMonthScreen, MonthScreen>()
            .AddScoped<IPresidentialDecisionMainDialog, PresidentialDecisionMainDialog>()
            .AddScoped<IPresidentialDecisionSubDialog, PresidentialDecisionSubDialog>()
            .AddScoped<IPresidentialDecisionActionDialog, PresidentialDecisionActionDialog>()
            .AddScoped<ILoanApplicationScreen, LoanApplicationScreen>()
            .AddScoped<ILoanApplicationResultScreen, LoanApplicationResultScreen>()
            .AddScoped<ITransferToSwissBankAccountScreen, TransferToSwissBankAccountScreen>()
            .AddScoped<IAssassinationScreen, AssassinationScreen>()
            .AddScoped<IAssassinationFailedScreen, AssassinationFailedScreen>()
            .AddScoped<IAssassinationSucceededScreen, AssassinationSucceededScreen>()
            .AddScoped<IRevolutionScreen, RevolutionScreen>()
            .AddScoped<IEscapeAttemptDialog, EscapeAttemptDialog>()
            .AddScoped<IHelicopterEscapeScreen, HelicopterEscapeScreen>()
            .AddScoped<IHelicopterWontStartScreen, HelicopterWontStartScreen>()
            .AddScoped<IHelicopterEngineFailureScreen, HelicopterEngineFailureScreen>()
            .AddScoped<IEscapeToLeftotoScreen, EscapeToLeftotoScreen>()
            .AddScoped<IGuerillasCelebratingScreen, GuerillasCelebratingScreen>()
            .AddScoped<IGuerillasMissedScreen, GuerillasMissedScreen>()
            .AddScoped<IRevolutionAskForHelpDialog, RevolutionAskForHelpDialog>()
            .AddScoped<IRevolutionNoAlliesScreen, RevolutionNoAlliesScreen>()
            .AddScoped<IRevolutionAllyLowPopularityScreen, RevolutionAllyLowPopularityScreen>()
            .AddScoped<IRevolutionStartedScreen, RevolutionStartedScreen>()
            .AddScoped<IRevolutionOverthrownScreen, RevolutionOverthrownScreen>()
            .AddScoped<IRevolutionCrushedDialog, RevolutionCrushedDialog>()
            .AddScoped<IWarThreatScreen, WarThreatScreen>()
            .AddScoped<IWarLeftotoInvadesScreen, WarLeftotoInvadesScreen>()
            .AddScoped<IWarWonScreen, WarWonScreen>()
            .AddScoped<IWarLostScreen, WarLostScreen>()
            .AddScoped<IWarExecutionScreen, WarExecutionScreen>()
            .AddScoped<IEndScreen, EndScreen>()
            // Controls: Specific
            .AddScoped<IAccountControl, AccountControl>()
            // Controls: Generic
            .AddScoped<IKeyPanel, KeyPanel>()
            .AddScoped<IPressAnyKeyControl, PressAnyKeyControl>()
            .AddScoped<IPressAnyKeyOrOptionControl, PressAnyKeyOrOptionControl>()
            .AddScoped<IPressAnyKeyWithYesControl, PressAnyKeyWithYesControl>()
            // Models
            .AddScoped<IGovernment>(sp => sp.GetRequiredService<IGameState>().GetGovernment())
            .AddScoped<IRevolution>(sp => sp.GetRequiredService<IGameState>().GetRevolution())
            // State & Configuration
            .AddSingleton<IGameDataProvider, GameDataProvider>()
            .AddScoped<IGameState, GameState>()
            .AddScoped<IAccountSettings, AccountSettings>()
            // Services
            .AddScoped<IStateManagementService, StateManagementService>()
            .AddScoped<IAccountService, AccountService>()
            .AddScoped<IStatsService, StatsService>()
            .AddScoped<IGovernmentService, GovernmentService>()
            .AddScoped<IGroupService, GroupService>()
            .AddScoped<IDecisionService, DecisionService>()
            .AddScoped<INewsService, NewsService>()
            .AddScoped<IAudienceService, AudienceService>()
            .AddScoped<IPlotService, PlotService>()
            .AddScoped<IHighScoreStore, InMemoryHighScoreStore>()
            .AddScoped<IScoreService, ScoreService>()
            .AddScoped<IRevolutionService, RevolutionService>()
            .AddScoped<IEscapeService, EscapeService>()
            .AddScoped<ILoanService, LoanService>()
            .AddScoped<IAssassinationService, AssassinationService>()
            .AddScoped<IWarService, WarService>()
            .AddScoped<IReportService, ReportService>()
            .AddScoped<IRandomService, RandomService>();
    }

    /// <summary>
    ///     Makes the game's random numbers follow the given seed, replacing the unpredictable sequence that
    ///     <see cref="AddDictatorGame"/> registers. Call it after <see cref="AddDictatorGame"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="seed">The seed to play with.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddGameSeed(this IServiceCollection services, GameSeed seed)
    {
        return services.AddGameSeed(_ => seed);
    }

    /// <summary>
    ///     Makes the game's random numbers follow a seed that is only known once the game's services are created, such
    ///     as one read from the web page's address. Call it after <see cref="AddDictatorGame"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="seedFactory">Works out the seed, once for the life of the application.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddGameSeed(this IServiceCollection services, Func<IServiceProvider, GameSeed> seedFactory)
    {
        return services
            .AddSingleton(seedFactory)
            .AddScoped<IRandomService>(sp => new RandomService(sp.GetRequiredService<GameSeed>().Value));
    }
}
