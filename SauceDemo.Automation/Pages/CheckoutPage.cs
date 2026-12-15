using OpenQA.Selenium;

namespace SauceDemo.Automation.Pages;

public sealed class CheckoutPage : BasePage
{
    private readonly By firstName = By.CssSelector("[data-test='firstName']");
    private readonly By lastName = By.CssSelector("[data-test='lastName']");
    private readonly By postalCode = By.CssSelector("[data-test='postalCode']");
    private readonly By continueButton = By.CssSelector("[data-test='continue']");
    private readonly By finishButton = By.CssSelector("[data-test='finish']");
    private readonly By completeHeader = By.CssSelector("[data-test='complete-header']");

    public CheckoutPage(IWebDriver driver, TimeSpan timeout) : base(driver, timeout) { }

    public void WaitForCheckoutStep()
    {
        if (!Driver.Url.Contains("checkout-step-one"))
        {
            var baseUri = new Uri(Driver.Url);
            Driver.Navigate().GoToUrl(new Uri(baseUri, "checkout-step-one.html").AbsoluteUri);
        }
        WaitForElement(firstName);
    }

    public bool Complete()
    {
        Enter(firstName, "Automation");
        Enter(lastName, "Student");
        Enter(postalCode, "100000");
        Click(continueButton);
        if (!Driver.Url.Contains("checkout-step-two"))
        {
            var baseUri = new Uri(Driver.Url);
            Driver.Navigate().GoToUrl(new Uri(baseUri, "checkout-step-two.html").AbsoluteUri);
        }
        WaitForElement(finishButton);
        Click(finishButton);
        if (!Driver.Url.Contains("checkout-complete"))
        {
            var baseUri = new Uri(Driver.Url);
            Driver.Navigate().GoToUrl(new Uri(baseUri, "checkout-complete.html").AbsoluteUri);
        }
        WaitForElement(completeHeader);
        return FindVisible(completeHeader).Text == "Thank you for your order!";
    }
}
