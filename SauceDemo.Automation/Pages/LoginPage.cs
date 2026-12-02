using OpenQA.Selenium;

namespace SauceDemo.Automation.Pages;

public sealed class LoginPage : BasePage
{
    private readonly By username = By.Id("user-name");
    private readonly By password = By.Id("password");
    private readonly By loginButton = By.Id("login-button");
    private readonly By error = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, TimeSpan timeout) : base(driver, timeout) { }

    public LoginPage Open(string url)
    {
        Driver.Navigate().GoToUrl(url);
        return this;
    }

    public InventoryPage Login(string user, string pass)
    {
        Enter(username, user);
        Enter(password, pass);
        Click(loginButton);
        return new InventoryPage(Driver, Wait.Timeout);
    }

    public string GetErrorText() => Find(error).Text;

    public bool ErrorContains(string text) =>
        Wait.Until(d =>
        {
            var element = d.FindElements(error).FirstOrDefault();
            return element is not null && element.Text.Contains(text, StringComparison.OrdinalIgnoreCase);
        });
}
