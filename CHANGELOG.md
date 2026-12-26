# Changelog

Notable changes to Dictator are recorded here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
The project has no tagged releases yet, so everything is listed under Unreleased. Changes made before December 2026
are in the git history.

## [Unreleased]

### Added

- `--seed` option for the console edition, so a game can be replayed exactly. The seed in use is shown in the terminal
  window's title.
- `?seed=` in the web edition's address does the same in the browser. The page shows the seed in use with a link to
  replay or share the game.
- Web edition: the sound and CRT scanline settings are remembered in the browser.
- Web edition: a tab icon, a page description, and a preview picture when the link is shared.
- Playwright browser smoke tests for the web edition, run in CI before every GitHub Pages deploy.
- Code coverage collected on every CI run, with a summary on the run page and an HTML report as an artifact.

### Changed

- Both editions play one shared game loop (`GameLoop`). The web edition used to have its own copy of the rules. A test
  plays whole games through both editions and checks that they show the same screens.
- All projects target .NET 10, with the SDK pinned in `global.json`. Test tooling was updated to current releases.
- A new game is reset only through `GameState.Initialise`, so starting values are defined in one place.
- Clearer names: `Engine.PurchaseHelicopter` (was `PurchasedHelicopter`) and the session `HighScore` (was `LastScore`).
- Nullable reference checks are on in every project.
- Compiler and analyzer warnings now fail the build, and NUnit's code checks run in every test project.
- Web edition on phones held upright: a compact header, the on-screen keys in two even rows and large enough to tap,
  and quick taps no longer zoom the page. Held sideways, the keys sit beside the screen so both fit without scrolling.
- Web edition: the white focus outline around the whole game is gone. The screen's frame is lit instead while typed keys
  go to the game.
- Web edition: the screen shrinks to fit shorter windows, so the screen and keys fit without scrolling on laptops such
  as 1280 × 720 and 1366 × 768.
- The README covers controls, the project structure, building, testing, coverage and replaying a game.

### Fixed

- The console edition no longer crashes in a terminal smaller than 56 × 24. It asks for a larger window and waits,
  including when the window is shrunk during a game.
- Centred text is placed at the true centre of the 32-column screen instead of one column to the left.
- Web edition: held-down keys no longer repeat, a key pressed early can no longer answer a decision that has not been
  shown yet, and a crash in the game loop now shows Blazor's error banner instead of freezing the game.
- Web edition: browser shortcuts such as Ctrl+C, and keys such as F11 or the volume keys, no longer count as a key press
  in the game.
- Web edition: pressing a focused on-screen key with Enter or Space now sends that key. It used to send Enter or Space
  instead, so choosing YES with the keyboard answered no.
- Decision option numbers below 1 are rejected instead of reading outside the option list.
- The group catalog was defined twice; it now lives in one place.
- Typos and misleading comments in the web edition's keyboard hint and the assassination rules.

### Security

- ASP.NET Core and Microsoft.Extensions packages updated to 10.0.16, which fixes CVE-2026-136568
  (GHSA-rqwp-67g9-2w53), a high-severity denial-of-service vulnerability in Microsoft.Extensions.Validation.
