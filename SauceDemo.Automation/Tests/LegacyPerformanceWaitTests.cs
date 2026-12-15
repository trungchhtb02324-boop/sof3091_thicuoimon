using System.Diagnostics;
using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Automation.Configuration;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

[Parallelizable(ParallelScope.Fixtures)]
public sealed class StandardPerformanceFixture : BaseTest
{
    [Test]
    [Retry(2)]
    public void StandardUser_FullFlow_ResponseTime()
    {
        var stopwatch = Stopwatch.StartNew();
        var login = new LoginPage(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds))
            .Open(Settings.BaseUrl);
        var inventory = login.Login("standard_user", "secret_sauce");

        Assert.That(inventory.TitleEquals("Products"), Is.True);
        var cart = inventory.AddFirstProductAndOpenCart();
        Assert.That(cart.HasItem(), Is.True);
        Assert.That(cart.Checkout().Complete(), Is.True);

        stopwatch.Stop();
        TestContext.Progress.WriteLine(
            $"STANDARD_USER full flow: {stopwatch.ElapsedMilliseconds} ms");
        Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(12)));
    }
}

[Parallelizable(ParallelScope.Fixtures)]
public sealed class PerformanceGlitchWaitFixture : BaseTest
{
    private static IEnumerable<PerformanceTestCaseData> PerformanceCases()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "performance_users.json");
        var json = File.ReadAllText(path);
        var cases = JsonSerializer.Deserialize<List<PerformanceTestCaseData>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        foreach (var testCase in cases ?? [])
        {
            yield return testCase;
        }
    }

    public static IEnumerable<PerformanceTestCaseData> TestCases => PerformanceCases();

    [TestCaseSource(nameof(TestCases))]
    [Retry(2)]
    public void Performance_DataDriven(PerformanceTestCaseData testCase)
    {
        var stopwatch = Stopwatch.StartNew();
        var login = new LoginPage(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds))
            .Open(Settings.BaseUrl);
        var inventory = login.Login(testCase.Username, testCase.Password);

        Assert.That(inventory.UrlContains("inventory.html"), Is.True);
        Assert.That(inventory.TitleEquals("Products"), Is.True);

        switch (testCase.Action)
        {
            case "Sort":
                Assert.That(inventory.SortBy("za"), Is.True);
                break;
            case "AddToCart":
                Assert.That(inventory.AddFirstProductAndOpenCart().HasItem(), Is.True);
                break;
            case "Checkout":
                Assert.That(inventory.AddFirstProductAndOpenCart().Checkout().Complete(), Is.True);
                break;
        }

        stopwatch.Stop();
        TestContext.Progress.WriteLine(
            $"{testCase.Name}: {stopwatch.ElapsedMilliseconds} ms (limit {testCase.ExpectedMaxSeconds}s)");
        Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(testCase.ExpectedMaxSeconds)),
            $"{testCase.Name} vuot nguong thoi gian.");
    }

    [Test]
    [Retry(2)]
    public void CompareStandardAndPerformanceGlitch_FullFlow()
    {
        var standardMs = RunFullFlow("standard_user");
        var performanceMs = RunFullFlow("performance_glitch_user");

        TestContext.Progress.WriteLine(
            $"Response comparison: standard={standardMs} ms, performance_glitch={performanceMs} ms");
        Assert.That(performanceMs, Is.LessThan(Settings.TimeoutSeconds * 1000));
    }

    private long RunFullFlow(string username)
    {
        var stopwatch = Stopwatch.StartNew();
        var login = new LoginPage(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds))
            .Open(Settings.BaseUrl);
        var inventory = login.Login(username, "secret_sauce");
        Assert.That(inventory.TitleEquals("Products"), Is.True);
        var cart = inventory.AddFirstProductAndOpenCart();
        Assert.That(cart.HasItem(), Is.True);
        Assert.That(cart.Checkout().Complete(), Is.True);
        stopwatch.Stop();
        return stopwatch.ElapsedMilliseconds;
    }
}
