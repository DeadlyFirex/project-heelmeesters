using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace project_heelmeesters.Tests.UI.Pages;

public class AuditTrailPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public AuditTrailPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/admin/audit";

    // ---- Locators ----
    private By AuditTable => By.CssSelector("table");
    private By AuditRows => By.CssSelector("table tbody tr");

    // ---- Navigation ----
    public AuditTrailPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(AuditTable);
        return this;
    }

    // ---- Assertions ----
    public bool IsLoaded()
    {
        try
        {
            return _driver.FindElement(AuditTable).Displayed;
        }
        catch
        {
            return false;
        }
    }

    public bool HasAuditRows()
    {
        return _driver.FindElements(AuditRows).Any();
    }

    // ---- Helpers ----
    private IWebElement WaitUntilVisible(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElement(locator);
            return el.Displayed ? el : null;
        })!;
    }
}
