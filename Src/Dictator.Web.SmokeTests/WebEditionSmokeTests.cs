using Microsoft.Playwright;

namespace Dictator.Web.SmokeTests;

/// <summary>
///     End-to-end checks that the published ZX Spectrum web edition boots in a real browser.
///     <para>
///         The tests need the published site: set <c>DICTATOR_WEB_ROOT</c> to the <c>wwwroot</c> folder produced by
///         <c>dotnet publish Src/Dictator.Web -c Release -o release</c> (i.e. <c>release/wwwroot</c>). Chromium must be
///         installed once: either run <c>playwright.ps1 install chromium</c> from the build output, or set
///         <c>DICTATOR_SMOKE_INSTALL_BROWSER=1</c> to let the test install it through Playwright's installer API.
///         Without <c>DICTATOR_WEB_ROOT</c> the tests are skipped, so a plain <c>dotnet test</c> stays fast and offline.
///         Set <c>DICTATOR_SMOKE_REQUIRED=1</c> (as CI does) to turn skips into failures.
///     </para>
/// </summary>
[TestFixture]
[Category("Smoke")]
public class WebEditionSmokeTests
{
    private const string CanvasSelector = "#spectrum-canvas";

    private StaticSiteHost? _host;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IPage _page = null!;
    private readonly List<string> _pageErrors = new();
    private readonly List<string> _consoleErrors = new();

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        string? webRoot = Environment.GetEnvironmentVariable("DICTATOR_WEB_ROOT");
        bool required = Environment.GetEnvironmentVariable("DICTATOR_SMOKE_REQUIRED") == "1";

        if (string.IsNullOrWhiteSpace(webRoot) || !Directory.Exists(webRoot))
        {
            SkipOrFail(required, "DICTATOR_WEB_ROOT is not set to a published wwwroot folder.");
        }

        _host = await StaticSiteHost.StartAsync(webRoot!);

        if (Environment.GetEnvironmentVariable("DICTATOR_SMOKE_INSTALL_BROWSER") == "1")
        {
            // Playwright's own installer entry point; equivalent to `playwright.ps1 install chromium`.
            int exitCode = Microsoft.Playwright.Program.Main(new[] { "install", "chromium" });
            Assert.That(exitCode, Is.EqualTo(0), "Playwright browser installation failed.");
        }
        try
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        }
        catch (PlaywrightException ex)
        {
            SkipOrFail(required, $"Playwright Chromium is not installed: {ex.Message}");
        }
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (_browser != null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();

        if (_host != null)
        {
            await _host.DisposeAsync();
        }
    }

    [SetUp]
    public async Task SetUp()
    {
        _pageErrors.Clear();
        _consoleErrors.Clear();

        _page = await _browser!.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = 1280, Height = 900 }
        });
        _page.PageError += (_, message) => _pageErrors.Add(message);
        _page.Console += (_, message) =>
        {
            if (message.Type == "error")
            {
                _consoleErrors.Add(message.Text);
            }
        };
    }

    [TearDown]
    public async Task TearDown()
    {
        await _page.CloseAsync();

        string[] serverErrors = _host?.TakeErrors() ?? [];
        Assert.That(serverErrors, Is.Empty, "The test web server could not serve: " + string.Join(" | ", serverErrors));
    }

    [Test]
    public async Task Home_LoadsBlazorAndRendersSpectrumCanvasWithoutErrors()
    {
        await _page.GotoAsync(_host!.BaseUrl);

        await _page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });
        await WaitForCanvasToHaveContentAsync();

        Assert.That(await _page.Locator(".loading-screen").CountAsync(), Is.EqualTo(0), "Loading screen should be replaced by the app.");
        Assert.That(await _page.Locator("#blazor-error-ui").IsVisibleAsync(), Is.False, "Blazor error banner must not be shown.");
        Assert.That(await _page.TitleAsync(), Does.Contain("Dictator"));
        Assert.That(_pageErrors, Is.Empty, "Unhandled page errors: " + string.Join(" | ", _pageErrors));
        Assert.That(_consoleErrors, Is.Empty, "Console errors: " + string.Join(" | ", _consoleErrors));
    }

    [Test]
    public async Task PageHead_PointsToImagesThatArePublished()
    {
        const string siteAddress = "https://sfvicente.github.io/Dictator/";

        await _page.GotoAsync(_host!.BaseUrl);

        string? icon = await _page.Locator("link[rel=icon]").GetAttributeAsync("href");
        string? touchIcon = await _page.Locator("link[rel=apple-touch-icon]").GetAttributeAsync("href");
        string? preview = await _page.Locator("meta[property='og:image']").GetAttributeAsync("content");
        Assert.That(preview, Does.StartWith(siteAddress), "Link previews need an absolute address.");

        foreach (string path in new[] { icon!, touchIcon!, preview![siteAddress.Length..] })
        {
            // A missing file is answered with the page itself, so check the type as well as the status.
            IAPIResponse response = await _page.APIRequest.GetAsync($"{_host.BaseUrl}/{path}");
            Assert.That(response.Status, Is.EqualTo(200), path);
            Assert.That(response.Headers["content-type"], Does.StartWith("image/"), path);
        }
    }

    [Test]
    public async Task IntroScreen_FlashAttributesAnimateWithoutInput()
    {
        await _page.GotoAsync(_host!.BaseUrl);
        await _page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });
        await WaitForCanvasToHaveContentAsync();

        // The intro screen uses FLASH attributes, which spectrum.js toggles every 320 ms without any input.
        string[] introFrames = await SampleCanvasFramesAsync();

        Assert.That(introFrames, Has.Length.GreaterThanOrEqualTo(2),
            "The intro screen's FLASH attributes should make the canvas alternate between frames on its own.");
    }

    [Test]
    public async Task PressingAKey_AdvancesFromIntroScreenToNextScreen()
    {
        await _page.GotoAsync(_host!.BaseUrl);
        await _page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });
        await WaitForCanvasToHaveContentAsync();

        // Record every frame the intro screen shows (both FLASH phases), so that the flashing alone
        // cannot satisfy the "screen changed" check below.
        string[] introFrames = await SampleCanvasFramesAsync();

        await _page.Locator(".monitor-frame").ClickAsync();
        await _page.Keyboard.PressAsync("Space");

        await _page.WaitForFunctionAsync(
            @"introFrames => !introFrames.includes(document.querySelector('#spectrum-canvas').toDataURL())",
            introFrames,
            new PageWaitForFunctionOptions { Timeout = 15_000 });

        Assert.That(introFrames, Does.Not.Contain(await GetCanvasSnapshotAsync()),
            "After a key press the canvas should show a screen other than the intro screen.");
        Assert.That(_pageErrors, Is.Empty, "Unhandled page errors: " + string.Join(" | ", _pageErrors));
    }

    [Test]
    public async Task SoundAndScanlineSettings_AreKeptAfterAReload()
    {
        ILocator scanlines = _page.Locator(".header-controls button").Nth(0);
        ILocator sound = _page.Locator(".header-controls button").Nth(1);

        await _page.GotoAsync(_host!.BaseUrl);
        await _page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });
        Assert.That(await scanlines.InnerTextAsync(), Is.EqualTo("CRT: ON"), "Scanlines should be on by default.");
        Assert.That(await sound.InnerTextAsync(), Is.EqualTo("BEEP: ON"), "Sound should be on by default.");

        await scanlines.ClickAsync();
        await sound.ClickAsync();
        await _page.WaitForFunctionAsync(
            "() => localStorage.getItem('dictator_scanlines') === 'off' && localStorage.getItem('dictator_sound') === 'off'");
        await _page.ReloadAsync();
        await _page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });

        Assert.That(await scanlines.InnerTextAsync(), Is.EqualTo("CRT: OFF"));
        Assert.That(await sound.InnerTextAsync(), Is.EqualTo("BEEP: OFF"));
        Assert.That(await _page.Locator(".monitor-frame.crt-scanlines").CountAsync(), Is.EqualTo(0));
        Assert.That(_pageErrors, Is.Empty, "Unhandled page errors: " + string.Join(" | ", _pageErrors));
    }

    [TestCase("Enter")]
    [TestCase("Space")]
    public async Task PressingAFocusedOnScreenKey_SendsOnlyThatKey(string pressedKey)
    {
        // Every key sent to the game plays a click: keyYes for Y, keyNo for any other key.
        await _page.AddInitScriptAsync(@"(() => {
            window.__keyClicks = [];
            let display;
            Object.defineProperty(window, 'spectrumDisplay', {
                configurable: true,
                get() { return display; },
                set(value) {
                    const playEffect = value.playEffect;
                    value.playEffect = name => {
                        if (name === 'keyYes' || name === 'keyNo') window.__keyClicks.push(name);
                        return playEffect(name);
                    };
                    display = value;
                }
            });
        })();");
        await _page.GotoAsync(_host!.BaseUrl);
        await _page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });

        // As a keyboard user would: move to the on-screen Y key and press it.
        await _page.Locator(".keypad-bar .key-yes").FocusAsync();
        await _page.Keyboard.PressAsync(pressedKey);
        await _page.WaitForTimeoutAsync(500);

        Assert.That(await _page.EvaluateAsync<string[]>("() => window.__keyClicks"), Is.EqualTo(new[] { "keyYes" }),
            "Pressing the focused on-screen Y key should send Y alone, not the key used to press it.");
    }

    [TestCase(320, 568)]
    [TestCase(360, 740)]
    [TestCase(390, 844)]
    public async Task OnAnUprightPhone_EverythingFitsAcrossAndTheKeysFormTwoRows(int width, int height)
    {
        IPage page = await OpenAtSizeAsync(width, height, isPhone: true);

        try
        {
            PageLayout layout = await MeasureLayoutAsync(page);

            Assert.That(layout.PageWidth, Is.LessThanOrEqualTo(width), "Nothing should stick out sideways.");
            Assert.That(layout.ScreenRight, Is.LessThanOrEqualTo(width));
            Assert.That(layout.KeyRows, Is.EqualTo(2), "The on-screen keys should form two even rows.");
            Assert.That(layout.SmallestKeyHeight, Is.GreaterThanOrEqualTo(44), "Keys should be big enough to tap.");
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    [TestCase(568, 320)]
    [TestCase(740, 360)]
    [TestCase(844, 390)]
    public async Task OnASidewaysPhone_TheScreenAndKeysFitWithoutScrolling(int width, int height)
    {
        IPage page = await OpenAtSizeAsync(width, height, isPhone: true);

        try
        {
            PageLayout layout = await MeasureLayoutAsync(page);

            Assert.That(layout.PageWidth, Is.LessThanOrEqualTo(width), "Nothing should stick out sideways.");
            Assert.That(layout.PageHeight, Is.LessThanOrEqualTo(height), "The page should not need scrolling.");
            Assert.That(layout.ScreenBottom, Is.LessThanOrEqualTo(height));
            Assert.That(layout.KeysBottom, Is.LessThanOrEqualTo(height));
            Assert.That(layout.SmallestKeyHeight, Is.GreaterThanOrEqualTo(44), "Keys should be big enough to tap.");
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    [Test]
    public async Task GameArea_ShowsItHasTheKeyboardByItsFrameNotAnOutline()
    {
        const string measure = @"() => {
            const shell = document.querySelector('.spectrum-shell');
            return [
                document.activeElement === shell ? 'focused' : 'not focused',
                getComputedStyle(shell).outlineStyle,
                getComputedStyle(document.querySelector('.monitor-frame')).borderTopColor
            ];
        }";

        await _page.GotoAsync(_host!.BaseUrl);
        await _page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });
        await _page.WaitForFunctionAsync("() => document.activeElement === document.querySelector('.spectrum-shell')");
        string[] focused = await _page.EvaluateAsync<string[]>(measure);

        await _page.EvaluateAsync("() => document.activeElement.blur()");

        // The frame's colour fades over 0.2s, so wait for it to change rather than reading it straight away.
        await _page.WaitForFunctionAsync(
            "focusedColour => getComputedStyle(document.querySelector('.monitor-frame')).borderTopColor !== focusedColour",
            focused[2],
            new PageWaitForFunctionOptions { Timeout = 5_000 });
        string[] blurred = await _page.EvaluateAsync<string[]>(measure);

        Assert.That(focused[1], Is.EqualTo("none"), "The browser's focus outline should not be drawn around the game.");
        Assert.That(blurred[0], Is.EqualTo("not focused"));
        Assert.That(blurred[2], Is.Not.EqualTo(focused[2]), "The screen's frame should show whether the game has the keyboard.");
    }

    [TestCase(1024, 600)]
    [TestCase(1280, 720)]
    [TestCase(1366, 768)]
    [TestCase(1920, 1080)]
    public async Task InALaptopOrDesktopWindow_TheScreenAndKeysFitWithoutScrolling(int width, int height)
    {
        IPage page = await OpenAtSizeAsync(width, height, isPhone: false);

        try
        {
            PageLayout layout = await MeasureLayoutAsync(page);

            Assert.That(layout.PageWidth, Is.LessThanOrEqualTo(width), "Nothing should stick out sideways.");
            Assert.That(layout.ScreenBottom, Is.LessThanOrEqualTo(height), "The whole screen should be in view.");
            Assert.That(layout.KeysBottom, Is.LessThanOrEqualTo(height), "The on-screen keys should be in view too.");
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    [Test]
    public async Task SeedInTheAddress_IsUsedAndShownWithAReplayLink()
    {
        await _page.GotoAsync(_host!.BaseUrl + "?seed=42");
        await _page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });

        ILocator seedNote = _page.Locator(".seed-note");
        await seedNote.WaitForAsync(new LocatorWaitForOptions { Timeout = 60_000 });

        Assert.That(await seedNote.Locator(".seed-value").InnerTextAsync(), Is.EqualTo("42"));
        Assert.That(await seedNote.Locator("a").GetAttributeAsync("href"), Does.EndWith("/?seed=42"));
        Assert.That(_pageErrors, Is.Empty, "Unhandled page errors: " + string.Join(" | ", _pageErrors));
    }

    [Test]
    public async Task SameSeedAndSameKeys_PlayOutTheSameGame()
    {
        string[] firstGame = await PlayRecordingScreensAsync(seed: 42);
        string[] secondGame = await PlayRecordingScreensAsync(seed: 42);

        Assert.That(firstGame.Distinct().Count(), Is.GreaterThan(5), "The key presses should move through several screens.");
        Assert.That(secondGame, Is.EqualTo(firstGame), "Two games with the same seed and keys should show the same screens.");
        Assert.That(_pageErrors, Is.Empty, "Unhandled page errors: " + string.Join(" | ", _pageErrors));
    }

    /// <summary>
    ///     Loads the game with a seed in a fresh page, presses a fixed sequence of keys and returns the text on the
    ///     screen after each one. Each key is pressed only once the game is waiting for it, so the result does not
    ///     depend on timing.
    /// </summary>
    private async Task<string[]> PlayRecordingScreensAsync(int seed)
    {
        // Wrap spectrumDisplay.render before the page defines it: Blazor caches the function on its first call.
        const string recordScreenText = @"(() => {
            const state = window.__screen = { text: '', renders: 0, effects: 0 };
            let display;
            Object.defineProperty(window, 'spectrumDisplay', {
                configurable: true,
                get() { return display; },
                set(value) {
                    const render = value.render;
                    value.render = (buffer, border) => {
                        let text = '';
                        for (let i = 0; i < buffer.length; i++) {
                            text += String.fromCharCode(buffer[i] & 0xFFFF) + (i % 32 === 31 ? '\n' : '');
                        }
                        state.text = text;
                        state.renders++;
                        return render(buffer, border);
                    };
                    const playEffect = value.playEffect;
                    value.playEffect = async name => {
                        state.effects++;
                        try { await playEffect(name); } finally { state.effects--; }
                    };
                    display = value;
                }
            });
        })();";

        IPage page = await _browser!.NewPageAsync();
        page.PageError += (_, message) => _pageErrors.Add(message);

        try
        {
            await page.AddInitScriptAsync(recordScreenText);
            await page.GotoAsync($"{_host!.BaseUrl}?seed={seed}");
            await page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });
            await WaitForScreenToSettleAsync(page);

            string[] keys = ["Space", "Space", "Space", "Space", "Space", "y", "1", "Space", "n", "2", "Space", "y",
                "Space", "3", "n", "Space", "y", "Space", "1", "Space", "n", "Space", "y", "Space", "Space"];
            var screens = new List<string>();

            foreach (string key in keys)
            {
                await page.Keyboard.PressAsync(key);
                await WaitForScreenToSettleAsync(page);
                screens.Add(await page.EvaluateAsync<string>("() => window.__screen.text"));
            }

            return screens.ToArray();
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    /// <summary>
    ///     Waits until no tune is playing and the game has drawn nothing new for a while, which means it is waiting for
    ///     the next key. Nothing is drawn during a tune either, and a key pressed then would be queued and might be
    ///     discarded, so a still screen is not enough.
    /// </summary>
    private static Task WaitForScreenToSettleAsync(IPage page) =>
        page.WaitForFunctionAsync(@"async () => {
            const screen = window.__screen;
            const before = screen.renders;
            if (before === 0 || screen.effects > 0) return false;
            await new Promise(resolve => setTimeout(resolve, 400));
            return screen.effects === 0 && screen.renders === before;
        }", null, new PageWaitForFunctionOptions { Timeout = 30_000, PollingInterval = 50 });

    private async Task<IPage> OpenAtSizeAsync(int width, int height, bool isPhone)
    {
        IPage page = await _browser!.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = width, Height = height },
            IsMobile = isPhone,
            HasTouch = isPhone
        });
        page.PageError += (_, message) => _pageErrors.Add(message);
        await page.GotoAsync(_host!.BaseUrl);
        await page.WaitForSelectorAsync(CanvasSelector, new PageWaitForSelectorOptions { Timeout = 60_000 });
        return page;
    }

    private static Task<PageLayout> MeasureLayoutAsync(IPage page) =>
        page.EvaluateAsync<PageLayout>(@"() => {
            const screen = document.querySelector('.monitor-frame').getBoundingClientRect();
            const keys = [...document.querySelectorAll('.keypad-bar .zx-key')].map(key => key.getBoundingClientRect());
            // Measured from the top of the page, in case focusing the game scrolled it.
            const top = window.scrollY;
            return {
                pageWidth: document.documentElement.scrollWidth,
                pageHeight: document.documentElement.scrollHeight,
                screenRight: screen.right,
                screenBottom: screen.bottom + top,
                keysBottom: Math.max(...keys.map(key => key.bottom)) + top,
                keyRows: new Set(keys.map(key => Math.round(key.top))).size,
                smallestKeyHeight: Math.min(...keys.map(key => key.height))
            };
        }");

    // Filled in by Playwright from the measurements, so it needs settable properties.
    private sealed class PageLayout
    {
        public double PageWidth { get; set; }
        public double PageHeight { get; set; }
        public double ScreenRight { get; set; }
        public double ScreenBottom { get; set; }
        public double KeysBottom { get; set; }
        public int KeyRows { get; set; }
        public double SmallestKeyHeight { get; set; }
    }

    private Task<string> GetCanvasSnapshotAsync() =>
        _page.EvaluateAsync<string>("() => document.querySelector('#spectrum-canvas').toDataURL()");

    /// <summary>
    ///     Samples the canvas for long enough to cover several FLASH periods (320 ms each) and returns the distinct frames seen.
    /// </summary>
    private Task<string[]> SampleCanvasFramesAsync() =>
        _page.EvaluateAsync<string[]>(@"async () => {
            const canvas = document.querySelector('#spectrum-canvas');
            const frames = new Set();
            for (let i = 0; i < 30; i++) {
                frames.add(canvas.toDataURL());
                await new Promise(resolve => setTimeout(resolve, 50));
            }
            return [...frames];
        }");

    private Task WaitForCanvasToHaveContentAsync() =>
        _page.WaitForFunctionAsync(
            @"() => {
                const canvas = document.querySelector('#spectrum-canvas');
                if (!canvas) return false;
                const data = canvas.getContext('2d').getImageData(0, 0, canvas.width, canvas.height).data;
                const first = (data[0] << 16) | (data[1] << 8) | data[2];
                for (let i = 4; i < data.length; i += 4) {
                    if (((data[i] << 16) | (data[i + 1] << 8) | data[i + 2]) !== first) return true;
                }
                return false;
            }",
            null,
            new PageWaitForFunctionOptions { Timeout = 60_000 });

    private static void SkipOrFail(bool required, string reason)
    {
        if (required)
        {
            Assert.Fail(reason);
        }

        Assert.Ignore(reason);
    }
}
