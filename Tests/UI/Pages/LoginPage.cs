using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace project_heelmeesters.Tests.UI.Pages;

public class LoginPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public LoginPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/login";

    // ---- Locators ----
    private By Email => By.Id("email");
    private By Password => By.Id("password");
    private By SubmitButton => By.XPath("//button[normalize-space()='Inloggen']");
    private By ErrorMessage => By.CssSelector("div.bg-red-100");

    // ---- Navigation ----
    public LoginPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(Email);
        return this;
    }

    // ---- Interactions ----
    public LoginPage EnterEmail(string email)
    {
        var el = WaitUntilVisible(Email);
        el.Clear();
        el.SendKeys(email);
        return this;
    }

    public LoginPage EnterPassword(string password)
    {
        var el = WaitUntilVisible(Password);
        el.Clear();
        el.SendKeys(password);
        return this;
    }

    public LoginPage Submit()
    {
        var btn = WaitUntilClickable(SubmitButton);
        btn.Click();
        return this;
    }

    // ---- Error Handling ----
    public string GetErrorMessage()
    {
        var el = _driver.FindElements(ErrorMessage).FirstOrDefault();
        return el?.Text.Trim() ?? string.Empty;
    }

    public bool IsErrorVisible()
    {
        var el = _driver.FindElements(ErrorMessage).FirstOrDefault();
        return el != null && el.Displayed;
    }

    private IWebElement WaitUntilVisible(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElement(locator);
            return el.Displayed ? el : null;
        });
    }

    private IWebElement WaitUntilClickable(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null;
        });
    }
}
