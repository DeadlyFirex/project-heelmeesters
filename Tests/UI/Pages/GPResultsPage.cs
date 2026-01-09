using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace project_heelmeesters.Tests.UI.Pages;

public class ResultsPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public ResultsPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    // ---- Locators ----
    private By ResultCards => By.CssSelector("[data-testid='result-card']");
    private By NoResultsMessage => By.CssSelector("[data-testid='no-results']");
    private By NoAccessMessage => By.CssSelector("[data-testid='access-denied']");

    // ---- State checks ----
    public bool HasAccess()
    {
        return _driver.FindElements(NoAccessMessage).Count == 0;
    }

    public bool HasResults()
    {
        return _driver.FindElements(ResultCards).Any();
    }

    public bool ShowsNoResultsMessage()
    {
        return _driver.FindElements(NoResultsMessage).Any();
    }
}
