using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Automation.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, TimeSpan timeout)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, timeout);
    }

    protected IWebElement Find(By locator) =>
        Wait.Until(d =>
        {
            var element = d.FindElements(locator).FirstOrDefault();
            return element is { Displayed: true, Enabled: true } ? element : null;
        });

    protected IWebElement FindVisible(By locator) =>
        Wait.Until(d =>
        {
            var element = d.FindElements(locator).FirstOrDefault();
            return element is { Displayed: true } ? element : null;
        });

    protected void WaitForElement(By locator) => FindVisible(locator);

    protected void Click(By locator) => Find(locator).Click();

    protected void Enter(By locator, string text)
    {
        var element = Find(locator);
        element.Clear();
        element.SendKeys(text);
    }

    public bool UrlContains(string value) =>
        Wait.Until(d => d.Url.Contains(value, StringComparison.OrdinalIgnoreCase));

    public bool TitleEquals(string value) =>
        Wait.Until(d => d.FindElements(By.CssSelector("[data-test='title']")).FirstOrDefault()?.Text == value);
}
