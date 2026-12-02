namespace SauceDemo.Automation.Configuration;

public sealed class LoginTestCaseData
{
    public string Name { get; init; } = "";
    public string Username { get; init; } = "";
    public string Password { get; init; } = "";
    public string ExpectedTitle { get; init; } = "";
    public string ExpectedError { get; init; } = "";
}
