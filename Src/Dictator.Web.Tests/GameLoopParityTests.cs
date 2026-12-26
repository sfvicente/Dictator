using System.Reflection;
using System.Text;
using Dictator.ConsoleInterface;
using Dictator.ConsoleInterface.Common;
using Dictator.Core;
using Dictator.Core.Models;
using Dictator.Web.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;

namespace Dictator.Web.Tests;

/// <summary>
///     Both editions play the shared <see cref="GameLoop"/>, but through different screens: the console's return the
///     player's answers directly, while the web's (<see cref="WebGameScreens"/>) wait for keys and turn them into
///     answers. These tests play whole games through <see cref="Game"/> and <see cref="WebGameRunner"/>, with the same
///     seed and the same answers, and check that they show the same screens, with the same contents, in the same order.
/// </summary>
[TestFixture]
public class GameLoopParityTests
{
    // The web screens draw this question themselves instead of going through IUserInterface, so it is left out of the
    // comparison. The player still answers it in both loops.
    private const string AskForHelpDialog = nameof(IUserInterface.DisplayRevolutionAskForHelpDialog);

    private const int MaxKeyPresses = 20_000;

    [TestCase(1)]
    [TestCase(7)]
    [TestCase(42)]
    [TestCase(1983)]
    [TestCase(20261224)]
    public async Task SameSeedAndAnswers_ShowTheSameScreensInBothEditions(int seed)
    {
        string[] console = PlayConsoleGame(seed);
        string[] web = await PlayWebGameAsync(seed);

        Assert.That(console, Has.Length.GreaterThan(20), "The game should get past its opening screens.");
        Assert.That(console[^2], Does.StartWith(nameof(IUserInterface.DisplayEndScreen)), "The game should end.");
        Assert.That(web, Is.EqualTo(console), DescribeFirstDifference(console, web));
    }

    private static string[] PlayConsoleGame(int seed)
    {
        var player = new ScriptedPlayer();

        // The console screens wait for their own keys and return the player's answer.
        IUserInterface ui = RecordingUserInterface.Create(out List<string> screens, (screen, arguments) =>
        {
            if (screen == nameof(IUserInterface.DisplayMonthScreen))
            {
                player.StartMonth();
            }

            return screen == AskForHelpDialog
                ? player.ChooseAlly(((Dictionary<int, Group>)arguments[1]!).Keys)
                : player.Answer(screen, arguments);
        });

        using ServiceProvider services = BuildServices(seed, ui);
        using IServiceScope scope = services.CreateScope();
        new Game(scope.ServiceProvider.GetRequiredService<IEngine>(), ui).PlaySingleGame();

        return screens.ToArray();
    }

    private static async Task<string[]> PlayWebGameAsync(int seed)
    {
        var player = new ScriptedPlayer();
        var console = new WebSpectrumConsoleService();
        (string Screen, object?[] Arguments)? unanswered = null;
        int keyPresses = 0;

        // The web screens only draw; the loop then waits for a key, which is answered here.
        IUserInterface ui = RecordingUserInterface.Create(out List<string> screens, (screen, arguments) =>
        {
            if (screen == nameof(IUserInterface.DisplayMonthScreen))
            {
                player.StartMonth();
            }

            unanswered = (screen, arguments);
            return null;
        });

        console.OnWaitingForKeyChanged += waiting =>
        {
            if (!waiting)
            {
                return;
            }

            if (++keyPresses > MaxKeyPresses)
            {
                throw new InvalidOperationException("The web game did not end.");
            }

            ConsoleKey key;

            if (unanswered is var (screen, arguments))
            {
                key = ToKey(player.Answer(screen, arguments));
            }
            else
            {
                // Every wait follows a new screen, except for the question the web screens draw themselves.
                Assert.That(ScreenText(console), Does.Contain("WHO are you ASKING for HELP"), "Unexpected wait for a key.");
                key = ToKey(player.ChooseAlly(ReadAllyNumbers(console)));
            }

            unanswered = null;
            console.SubmitKey(key);
        };

        using ServiceProvider services = BuildServices(seed, ui);
        using IServiceScope scope = services.CreateScope();
        var runner = new WebGameRunner(
            scope.ServiceProvider.GetRequiredService<IEngine>(), ui, console, Mock.Of<IJSRuntime>());

        await runner.PlaySingleGameAsync();

        return screens.ToArray();
    }

    private static ServiceProvider BuildServices(int seed, IUserInterface ui)
    {
        var services = new ServiceCollection();
        services.AddDictatorGame().AddGameSeed(new GameSeed(seed));
        services.AddScoped(_ => ui);
        return services.BuildServiceProvider();
    }

    private static string DescribeFirstDifference(string[] console, string[] web)
    {
        int index = 0;

        while (index < console.Length && index < web.Length && console[index] == web[index])
        {
            index++;
        }

        return $"First difference at screen {index}: console showed " +
               $"\"{(index < console.Length ? console[index] : "nothing more")}\", web showed " +
               $"\"{(index < web.Length ? web[index] : "nothing more")}\". " +
               $"Before that: {string.Join(" > ", console.Skip(Math.Max(0, index - 4)).Take(Math.Min(index, 4)))}";
    }

    private static string ScreenText(WebSpectrumConsoleService console)
    {
        SpectrumCell[,] cells = console.GetBufferSnapshot();
        var text = new StringBuilder();

        for (int row = 0; row < cells.GetLength(0); row++)
        {
            for (int column = 0; column < cells.GetLength(1); column++)
            {
                text.Append(cells[row, column].Character);
            }

            text.Append('\n');
        }

        return text.ToString();
    }

    // The dialog lists each possible ally as "<number> <name>" below the question, one per line.
    private static IEnumerable<int> ReadAllyNumbers(WebSpectrumConsoleService console) =>
        ScreenText(console).Split('\n')
            .Skip(13).Take(8)
            .Select(line => line.Trim())
            .Where(line => line.Length > 1 && char.IsDigit(line[0]) && line[1] == ' ')
            .Select(line => line[0] - '0');

    private static ConsoleKey ToKey(object? answer) => answer switch
    {
        DialogResult.Yes => ConsoleKey.Y,
        DialogResult.No => ConsoleKey.N,
        DecisionType type => type == DecisionType.None ? ConsoleKey.D6 : ConsoleKey.D0 + (int)type,
        int option => ConsoleKey.D0 + option,
        _ => ConsoleKey.Spacebar
    };

    /// <summary>
    ///     A stand-in for the game's screens that records each one as it is shown, with what it shows at that moment,
    ///     and answers questions through a callback. Answers are given in the console screens' own types.
    /// </summary>
    public class RecordingUserInterface : DispatchProxy
    {
        private List<string> _screens = null!;
        private Func<string, object?[], object?> _answer = null!;

        public static IUserInterface Create(out List<string> screens, Func<string, object?[], object?> answer)
        {
            IUserInterface ui = Create<IUserInterface, RecordingUserInterface>();
            var recorder = (RecordingUserInterface)(object)ui;
            recorder._screens = screens = [];
            recorder._answer = answer;
            return ui;
        }

        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            object?[] arguments = args ?? [];

            if (method!.Name != AskForHelpDialog)
            {
                _screens.Add($"{method.Name}({string.Join(", ", arguments.Select(Describe))})");
            }

            object? answer = _answer(method.Name, arguments);
            Type returnType = method.ReturnType;

            // A screen without a question, or one whose answer the loop reads from the keyboard instead.
            return answer is null && returnType.IsValueType && returnType != typeof(void)
                ? Activator.CreateInstance(returnType)
                : answer;
        }

        private static string Describe(object? argument) => argument switch
        {
            null => "null",
            int or string or bool or Enum => argument.ToString()!,
            Score score => $"score {score.TotalScore}, best {score.HighestScore}",
            Account account => $"treasury {account.TreasuryBalance}, swiss {account.SwissBankAccountBalance}",
            GameAction action => action.Text,
            PoliceReportRequest request =>
                $"report {request.HasEnoughBalance}/{request.IsPlayerPopularWithSecretPolice}/{request.HasPoliceEnoughStrength}",
            Decision[] decisions => string.Join(" / ", decisions.Select(decision => decision.Text)),
            _ => argument.GetType().Name
        };
    }

    /// <summary>
    ///     Answers every question the same way in both editions, varying the answers so that a game visits many screens.
    ///     Its choices depend only on the order of the questions it is asked.
    /// </summary>
    private sealed class ScriptedPlayer
    {
        private int _month;
        private int _questions;
        private bool _hasChosenThisMonth;

        public void StartMonth()
        {
            _month++;
            _hasChosenThisMonth = false;
        }

        /// <summary>Gets the answer to a question, or <c>null</c> for a screen that only needs a key to continue.</summary>
        public object? Answer(string screen, object?[] arguments) => screen switch
        {
            nameof(IUserInterface.DisplayPoliceReportRequestDialog) => AnswerPoliceReport((PoliceReportRequest)arguments[0]!),
            nameof(IUserInterface.DisplayAudienceDecisionDialog) => YesUnless(4),
            nameof(IUserInterface.DisplayAdviceRequestDialog) => YesOnly(5),
            nameof(IUserInterface.DisplayPresidentialDecisionMainDialog) => ChooseDecisionType(),
            nameof(IUserInterface.DisplayPresidentialDecisionSubDialog) => _month % 6 + 1,
            nameof(IUserInterface.DisplayPresidentialDecisionActionDialog) => YesUnless(6),
            nameof(IUserInterface.DisplayRevolutionCrushedDialog) => YesOnly(2),
            nameof(IUserInterface.DisplayEscapeAttemptDialog) => YesOnly(2),
            _ => null
        };

        public int ChooseAlly(IEnumerable<int> allies) => allies.Min();

        // A real player is only offered a report that is available; otherwise the screen just says so.
        private DialogResult AnswerPoliceReport(PoliceReportRequest request) =>
            request.HasEnoughBalance && request.IsPlayerPopularWithSecretPolice && request.HasPoliceEnoughStrength
                ? YesOnly(3)
                : DialogResult.No;

        // One decision a month at most, so that the menu cannot loop forever on an unavailable option.
        private DecisionType ChooseDecisionType()
        {
            if (_hasChosenThisMonth)
            {
                return DecisionType.None;
            }

            _hasChosenThisMonth = true;
            return (DecisionType)(_month % 5 + 1);
        }

        private DialogResult YesOnly(int every) => ++_questions % every == 0 ? DialogResult.Yes : DialogResult.No;

        private DialogResult YesUnless(int every) => ++_questions % every == 0 ? DialogResult.No : DialogResult.Yes;
    }
}
