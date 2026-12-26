# Welcome to Dictator!

[![Play in Browser (ZX Spectrum Edition)](https://img.shields.io/badge/Play_Online-ZX_Spectrum_48K_Edition-00d7d7?style=for-the-badge&logo=github)](https://sfvicente.github.io/Dictator/)
[![CI Build and Test](https://github.com/sfvicente/Dictator/actions/workflows/ci.yml/badge.svg)](https://github.com/sfvicente/Dictator/actions/workflows/ci.yml)

This project is a C# remake of the [ZX Spectrum](https://en.wikipedia.org/wiki/ZX_Spectrum "ZX Spectrum") game *Dictator* created
by _[Don Priestley](https://en.wikipedia.org/wiki/Don_Priestley)_ and published by [Dk'Tronics](https://en.wikipedia.org/wiki/DK%27Tronics "Dk'Tronics")
in 1983. The original game was developed using [Sinclair Basic](https://en.wikipedia.org/wiki/Sinclair_BASIC).

## General Information

_Dictator_ is a satirical strategy/management simulation game. The player takes on the role of the unscrupulous dictator of the
fictional banana republic Ritimba. The country is a notoriously unstable developing country, which is constantly on the verge
of civil war and whose main export are bananas.

The country is composed of several groups such as the peasants, the landowners, and the military. It also interacts with external
groups. Each of these groups tries to strengthen its own position at the expense of the others. The only neighbouring state of Ritimba
is the People's Republic of Leftoto, a left-wing agricultural country that is sponsored by Russia. In between the countries
there is a mountain range that serves as a refuge for the guerrillas, whose only purpose in life is to free Ritimba from the tyranny
of the player's dictatorship.

<p float="left">
<img src="Images/dictator1.png" width="350" />
<img src="Images/dictator2.png" width="350" />
<img src="Images/dictator3.png" width="350" />
<img src="Images/dictator4.png" width="350" />
<img src="Images/dictator5.png" width="350" />
<img src="Images/dictator6.png" width="350" />
</p>
<center><sup>Screenshots from the original game</sup></center>

## Objective

The objective of the game is to stay alive and in power as long as you can, while transferring as much state money and development
aid as possible to the player's private *Swiss* bank account.

## Game Mechanics

The game runs in rounds, with each round corresponding to one month. At the beginning of the month there is an audience in which one
of the groups puts forward a petition that the player can accept or reject. This either improves or worsens further relations with
groups. When a player's popularity with a group decreases too much, it can trigger revolutions or assassination attempts.

The game is deliberately designed in such a way that it is impossible to keep the country stable in the long term. Sooner or later
one or more groups will become unhappy and plot or rebel against you. It is therefore important to be resource efficient to
get away alive and as much money as possible when everything collapses in the end.  

As a game progresses, there is a constantly decreasing number of possible courses of action and an ongoing escalation of the political
situation. This is due to randomly interspersed events that the game generates. A game frequently ends with a revolution or
assassination attempt by a dissatisfied group, which can result in the death of the dictator.

## Controls

The game is played entirely from the keyboard, as on the original Spectrum:

| Key | Action |
| --- | --- |
| **Y** | Answer *yes*: accept a petition, ask for advice, request a police report |
| **N** (or any other key) | Answer *no* |
| **1**–**6** | Choose an option in the presidential decision menus and when asking a group for help |
| Any key | Continue to the next screen |

In the browser edition you can also click the on-screen keys below the display, and toggle the CRT scanlines and sound from the
header. Both settings are remembered for your next visit.

## Play Online or Locally

- **Play in Browser (ZX Spectrum 48K Display)**: Visit **[https://sfvicente.github.io/Dictator/](https://sfvicente.github.io/Dictator/)** to play directly in your browser with an authentic `256×192` + border ZX Spectrum display, Sinclair ROM font, custom UDG graphics, `1.6 Hz` `FLASH` attributes, CRT scanlines, and 1-bit `BEEP` audio.
- **Run Web Edition Locally**:
  ```bash
  dotnet run --project Src/Dictator.Web/Dictator.Web.csproj
  ```
- **Run Console Edition Locally**:
  ```bash
  dotnet run --project Src/Dictator/Dictator.csproj
  ```
  The console edition needs a terminal window of at least 56 × 24 characters. In a smaller window it asks you to
  enlarge it and starts as soon as you do.

Running locally requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (the exact version is pinned in `global.json`).

The high score is kept between games: the browser edition stores it in the browser's local storage, and the console edition in a
`Dictator/highscore.txt` file under your local application data folder (for example `%LOCALAPPDATA%` on Windows).

### Replaying a Game

Every console game is driven by a random seed, which is shown in the terminal window's title, for example
`Dictator (seed 1934865127)`. Pass it back with `--seed` to play the same game again: with the same answers, the
same events, news and results follow. This is also the easiest way to reproduce a bug.

```bash
dotnet run --project Src/Dictator/Dictator.csproj -- --seed 1934865127
```

The seed must be a whole number (`--seed=42` works too). Without `--seed`, a new seed is picked for each run.

The browser edition works the same way through the page address: open
[https://sfvicente.github.io/Dictator/?seed=42](https://sfvicente.github.io/Dictator/?seed=42) to play seed 42. The seed
in use is shown under the keyboard, with a **Replay this game** link that you can also share. Without a seed in the
address, or with one that is not a whole number, a new seed is picked.

In both editions the seed fixes the whole session, so the first game after starting replays exactly; later games in
the same session continue the same sequence.

## Project Structure

The game rules are kept separate from the user interface, so both editions share the same engine and the same screens.

| Folder | Project | Purpose |
| --- | --- | --- |
| `Src/Dictator.Core` | `Dictator.Core` | Game rules and state: groups, petitions, treasury, plots, revolutions, scoring. No UI code. |
| `Src/Dictator.ConsoleInterface` | `Dictator.ConsoleInterface` | Every screen and dialog, drawn through an `IConsoleService` abstraction, plus the terminal implementation of it and the game loop (`GameLoop`) that both editions play. |
| `Src/Dictator` | `Dictator` | Console edition: the application entry point and dependency injection setup. |
| `Src/Dictator.Web` | `Dictator.Web` | Browser edition (Blazor WebAssembly): an `IConsoleService` that draws on a ZX Spectrum-style canvas, and screens for the shared game loop that wait for keys without blocking the page. |
| `Src/Dictator.Core.Tests` | `Dictator.Core.Tests` | Unit tests for the game rules. |
| `Src/Dictator.ConsoleInterfaces.Tests` | `Dictator.ConsoleInterfaces.Tests` | Unit tests for the screens, the console game and the dependency injection setup. |
| `Src/Dictator.Web.Tests` | `Dictator.Web.Tests` | Unit tests for the web edition's game, canvas console, keyboard and seed links, and a check that both editions play the same game from the same seed. |
| `Src/Dictator.Web.SmokeTests` | `Dictator.Web.SmokeTests` | Browser smoke tests that load the published web edition in headless Chromium. |

Many comments in the engine reference the line numbers of the original Sinclair BASIC listing that the logic was ported from.

## Building and Testing

Build the solution and run the unit tests:

```bash
dotnet build Src/Dictator.sln
dotnet test Src/Dictator.sln
```

Compiler and analyzer warnings fail the build (set in `Src/Directory.Build.props`). The one exception is a warning that a
package has a newly published vulnerability: it stays a warning, so that it cannot block a deploy on its own.

The browser smoke tests are skipped unless they are pointed at a published copy of the web edition. To run them:

```bash
# Publish the web edition
dotnet publish Src/Dictator.Web/Dictator.Web.csproj -c Release -o release

# Build the smoke tests and install Chromium for Playwright (once)
dotnet build Src/Dictator.Web.SmokeTests/Dictator.Web.SmokeTests.csproj -c Release
pwsh Src/Dictator.Web.SmokeTests/bin/Release/net10.0/playwright.ps1 install chromium

# Run them against the published site
DICTATOR_WEB_ROOT=release/wwwroot dotnet test Src/Dictator.Web.SmokeTests/Dictator.Web.SmokeTests.csproj -c Release --no-build
```

The smoke tests use these environment variables:

| Variable | Effect |
| --- | --- |
| `DICTATOR_WEB_ROOT` | Path to the published `wwwroot` folder. Without it the smoke tests are skipped. |
| `DICTATOR_SMOKE_REQUIRED=1` | Fail instead of skipping when the site or Chromium is missing (used in CI). |
| `DICTATOR_SMOKE_INSTALL_BROWSER=1` | Let the tests install Chromium themselves instead of running `playwright.ps1`. |

### Code Coverage

To see which code the unit tests exercise, collect coverage while testing and turn it into a report with
[ReportGenerator](https://reportgenerator.io/), which is pinned as a local .NET tool in `dotnet-tools.json`:

```bash
dotnet tool restore
dotnet test Src/Dictator.sln --collect:"XPlat Code Coverage" --results-directory coverage
dotnet reportgenerator -reports:"coverage/**/coverage.cobertura.xml" -targetdir:coverage/report -reporttypes:Html
```

Then open `coverage/report/index.html` to browse coverage per class, line by line. The `coverage/` folder is ignored by git.

### Continuous Integration

GitHub Actions runs the build, the unit tests and the browser smoke tests on pushes to `main`, `feature/**` and `fix/**`
branches and on pull requests to `main`. The web edition is deployed to GitHub Pages from `main`, and only after the unit tests
and the smoke tests pass.

Every CI run also measures code coverage: a summary appears on the run's **Summary** page, and the full HTML report can be
downloaded as the `coverage-report` artifact.

## Future Development

- A modern version of the game built with _Unity_ or a similar framework, with new original graphics and support for mobile
  devices.
- Online play with a shared high score table, instead of a single score stored on each device.

## License

This project is licensed under the [MIT License](LICENSE).