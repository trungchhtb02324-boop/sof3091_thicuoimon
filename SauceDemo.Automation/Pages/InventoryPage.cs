using OpenQA.Selenium;

namespace SauceDemo.Automation.Pages;

public sealed class InventoryPage : BasePage
{
    private readonly By title = By.CssSelector("[data-test='title']");
    private readonly By firstAddToCart = By.CssSelector("[data-test^='add-to-cart']");
    private readonly By cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By sort = By.CssSelector("[data-test='product-sort-container']");

    public InventoryPage(IWebDriver driver, TimeSpan timeout) : base(driver, timeout) { }

    public string Title => Find(title).Text;

    public CartPage AddFirstProductAndOpenCart()
    {
        Click(firstAddToCart);
        Click(cartLink);
        return new CartPage(Driver, Wait.Timeout);
    }

    public bool SortBy(string value)
    {
        var element = Find(sort);
        var select = new OpenQA.Selenium.Support.UI.SelectElement(element);
        select.SelectByValue(value);
        return true;
    }
}
