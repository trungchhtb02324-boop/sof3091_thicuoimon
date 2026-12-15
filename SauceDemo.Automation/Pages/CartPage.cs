using OpenQA.Selenium;

namespace SauceDemo.Automation.Pages;

public sealed class CartPage : BasePage
{
    private readonly By cartItem = By.CssSelector("[data-test='inventory-item']");
    private readonly By checkoutButton = By.CssSelector("[data-test='checkout']");

    public CartPage(IWebDriver driver, TimeSpan timeout) : base(driver, timeout) { }

    public bool HasItem() => Wait.Until(d => d.FindElements(cartItem).Count > 0);

    public CheckoutPage Checkout()
    {
        if (!Driver.Url.Contains("cart.html"))
        {
            var baseUri = new Uri(Driver.Url);
            Driver.Navigate().GoToUrl(new Uri(baseUri, "cart.html").AbsoluteUri);
        }
        WaitForElement(checkoutButton);
        Click(checkoutButton);
        var checkout = new CheckoutPage(Driver, Wait.Timeout);
        checkout.WaitForCheckoutStep();
        return checkout;
    }
}
