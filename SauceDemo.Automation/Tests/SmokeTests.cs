using NUnit.Framework;
using SauceDemo.Automation.Pages;
using OpenQA.Selenium;

namespace SauceDemo.Automation.Tests;

public sealed class SmokeTests : BaseTest
{
    [Test]
    public void OpenSauceDemoAndCheckTitle()
    {
        var login = new LoginPage(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds)).Open(Settings.BaseUrl);
        Assert.That(Driver.Title, Is.EqualTo("Swag Labs"));
        Capture("open-saucedemo");
    }

    [Test]
    public void LoginAndAddProductToCart()
    {
        var login = new LoginPage(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds)).Open(Settings.BaseUrl);
        var inventory = login.Login("standard_user", "secret_sauce");

        Assert.That(inventory.UrlContains("inventory.html"), Is.True);
        Assert.That(inventory.Title, Is.EqualTo("Products"));

        var cart = inventory.AddFirstProductAndOpenCart();
        Assert.That(cart.HasItem(), Is.True);
        Capture("login-and-cart");
    }

    private void Capture(string name)
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "screenshots");
        directory = Path.GetFullPath(directory);
        Directory.CreateDirectory(directory);
        ((ITakesScreenshot)Driver).GetScreenshot()
            .SaveAsFile(Path.Combine(directory, $"{name}.png"));
    }
}
