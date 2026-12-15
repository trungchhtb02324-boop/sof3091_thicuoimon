using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Automation.Configuration;

namespace SauceDemo.Automation.Tests;

[Parallelizable(ParallelScope.Fixtures)]
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected AppSettings Settings = null!;

    [SetUp]
    public void SetUp()
    {
        Settings = AppSettings.Load();

        var options = new ChromeOptions();
        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--no-sandbox");
        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        Driver = new ChromeDriver(options);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        TestContext.Progress.WriteLine($"START {TestContext.CurrentContext.Test.Name}");
    }

    [TearDown]
    public void TearDown()
    {
        var result = TestContext.CurrentContext.Result.Outcome.Status;
        if (result == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            try
            {
                var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
                var directory = Path.GetFullPath(Path.Combine(
                    AppContext.BaseDirectory, "..", "..", "..", "screenshots"));
                Directory.CreateDirectory(directory);
                var name = $"{Sanitize(TestContext.CurrentContext.Test.Name)}-{DateTime.UtcNow:yyyyMMdd-HHmmss}.png";
                var path = Path.Combine(directory, name);
                screenshot.SaveAsFile(path);
                TestContext.AddTestAttachment(path, "Failure screenshot");
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Could not capture screenshot: {ex.Message}");
            }
        }

        TestContext.Progress.WriteLine($"END {TestContext.CurrentContext.Test.Name} - {result}");
        Driver?.Quit();
        Driver?.Dispose();
    }

    private static string Sanitize(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return string.Concat(value.Select(ch => invalid.Contains(ch) ? '_' : ch));
    }
}
