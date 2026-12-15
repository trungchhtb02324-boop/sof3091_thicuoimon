using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Automation.Configuration;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

public sealed class DataDrivenLoginTests : BaseTest
{
    private static IEnumerable<LoginTestCaseData> LoginCases()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "login-cases.json");
        var json = File.ReadAllText(path);
        var cases = JsonSerializer.Deserialize<List<LoginTestCaseData>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        foreach (var testCase in cases ?? [])
        {
            yield return testCase;
        }
    }

    public static IEnumerable<LoginTestCaseData> TestCases => LoginCases();

    [TestCaseSource(nameof(TestCases))]
    public void Login_DataDriven(LoginTestCaseData testCase)
    {
        var login = new LoginPage(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds)).Open(Settings.BaseUrl);
        var inventory = login.Login(testCase.Username, testCase.Password);

        if (!string.IsNullOrEmpty(testCase.ExpectedError))
        {
            Assert.That(login.ErrorContains(testCase.ExpectedError), Is.True);
        }
        else
        {
            Assert.That(inventory.UrlContains("inventory.html"), Is.True);
            Assert.That(inventory.Title, Is.EqualTo(testCase.ExpectedTitle));
        }
    }
}
