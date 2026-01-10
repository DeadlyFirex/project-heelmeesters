using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace project_heelmeesters.Tests.UI.Pages;

public class DeclarationPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public DeclarationPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string DashboardUrl => "http://localhost:55050/administrative/declarations";

    private By DeclarationsNavButton => By.CssSelector("[data-test='nav-declaraties']");
    private By PageTitle => By.XPath("//h1[contains(text(), 'Declaraties')]");
    private By Table => By.TagName("table");

    public DeclarationPage GoToDashboard()
    {
        _driver.Navigate().GoToUrl(DashboardUrl);
        _wait.Until(d => d.FindElement(DeclarationsNavButton).Displayed);
        return this;
    }

    public void ClickDeclarationsNavigation()
    {
        var btn = _wait.Until(d => d.FindElement(DeclarationsNavButton));
        btn.Click();

        _wait.Until(d => d.FindElement(PageTitle).Displayed);
    }

    public void ClickSubmitOnFirstAvailable()
    {
        var submitButton = By.XPath("//table//tr[1]//button[contains(text(), 'Versturen')]");
        var btn = _driver.FindElement(submitButton);
        btn.Click();
    }

    public List<string> GetAllStatuses()
    {
        var statusCells = _driver.FindElements(By.XPath("//table//tr/td[@class='status']"));
        return statusCells.Select(cell => cell.Text.Trim()).ToList();
    }

    public bool IsTableDisplayed() => _driver.FindElements(Table).Any(t => t.Displayed);
}