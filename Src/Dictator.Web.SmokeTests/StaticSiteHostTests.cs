namespace Dictator.Web.SmokeTests;

/// <summary>
///     Checks the smoke tests' own web server. These run without a browser or a published site.
/// </summary>
[TestFixture]
public class StaticSiteHostTests
{
    private string _webRoot = null!;
    private StaticSiteHost _host = null!;
    private HttpClient _client = null!;

    [SetUp]
    public async Task SetUp()
    {
        _webRoot = Directory.CreateTempSubdirectory("dictator-site-").FullName;
        await File.WriteAllTextAsync(Path.Combine(_webRoot, "index.html"), "<!DOCTYPE html><title>shell</title>");
        await File.WriteAllTextAsync(Path.Combine(_webRoot, "app.js"), "console.log('app');");
        _host = await StaticSiteHost.StartAsync(_webRoot);
        _client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
    }

    [TearDown]
    public async Task TearDown()
    {
        _client.Dispose();
        await _host.DisposeAsync();
        Directory.Delete(_webRoot, recursive: true);
    }

    [Test]
    public async Task ServingAFile_SendsItWithItsTypeAndRecordsNoError()
    {
        using HttpResponseMessage response = await _client.GetAsync($"{_host.BaseUrl}/app.js");

        Assert.That((int)response.StatusCode, Is.EqualTo(200));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/javascript"));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("console.log('app');"));
        Assert.That(_host.TakeErrors(), Is.Empty);
    }

    [Test]
    public async Task AnUnknownAddress_GetsThePageShell()
    {
        using HttpResponseMessage response = await _client.GetAsync($"{_host.BaseUrl}/some/route");

        Assert.That(await response.Content.ReadAsStringAsync(), Does.Contain("<title>shell</title>"));
        Assert.That(_host.TakeErrors(), Is.Empty);
    }

    [Test]
    public async Task AFileThatCannotBeRead_IsAnsweredWith500AndRecorded()
    {
        // Hold the file open exclusively, so the server cannot read it.
        await using (new FileStream(Path.Combine(_webRoot, "app.js"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            using HttpResponseMessage response = await _client.GetAsync($"{_host.BaseUrl}/app.js");

            Assert.That((int)response.StatusCode, Is.EqualTo(500));
        }

        string[] errors = _host.TakeErrors();
        Assert.That(errors, Has.Length.EqualTo(1));
        Assert.That(errors[0], Does.StartWith("/app.js: IOException"));
        Assert.That(_host.TakeErrors(), Is.Empty, "Errors should be reported once.");
    }
}
