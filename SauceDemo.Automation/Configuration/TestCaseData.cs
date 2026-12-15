namespace SauceDemo.Automation.Configuration;

public sealed class LoginTestCaseData
{
    public string Name { get; init; } = "";
    public string Username { get; init; } = "";
    public string Password { get; init; } = "";
    public string ExpectedTitle { get; init; } = "";
    public string ExpectedError { get; init; } = "";
}

public sealed class PerformanceTestCaseData
{
    public string Name { get; init; } = "";
    public string Username { get; init; } = "";
    public string Password { get; init; } = "secret_sauce";
    public string Action { get; init; } = "Login";
    public int ExpectedMaxSeconds { get; init; } = 15;
}
