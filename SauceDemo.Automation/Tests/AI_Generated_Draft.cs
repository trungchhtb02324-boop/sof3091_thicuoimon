using OpenQA.Selenium;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

// Ban ai da tham dinh: locator va Wait duoc sua thanh POM chuan, khong Sleep va khong XPath dai.
public sealed class AI_Generated_Draft
{
    public bool Execute(IWebDriver driver, TimeSpan timeout, string baseUrl)
    {
        var inventory = new LoginPage(driver, timeout)
            .Open(baseUrl)
            .Login("performance_glitch_user", "secret_sauce");
        return inventory.TitleEquals("Products");
    }
}
