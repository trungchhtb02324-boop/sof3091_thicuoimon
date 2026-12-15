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
        Click(checkoutButton);
        var checkout = new CheckoutPage(Driver, Wait.Timeout);
        checkout.WaitForCheckoutStep();
        return checkout;
    }
}
