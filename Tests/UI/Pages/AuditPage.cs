using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace project_heelmeesters.Tests.UI.Pages;

public class AuditLogPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public AuditLogPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    const string Url = "http://localhost:8080/admin/audittrails";

    // ---- Locators ----

    // Page title
    private By PageTitle => By.XPath("//h2[text()='Audit log']");

    // Filters
    private By TypeFilter => By.CssSelector("select");
    private By DateFilter => By.CssSelector("input[type='date']");
    private By TextFilter => By.CssSelector("input[placeholder='Zoek in details']");

    // Table
    private By AuditTable => By.CssSelector("table");
    private By TableRows => By.CssSelector("tbody tr");

    // Loading & error
    private By LoadingMessage => By.XPath("//*[contains(text(),'Audit logs laden')]");
    private By ErrorMessage => By.CssSelector("div.text-red-600");

    // Pagination
    private By PreviousPageButton => By.XPath("//button[text()='Vorige']");
    private By NextPageButton => By.XPath("//button[text()='Volgende']");
    private By PageIndicator => By.XPath("//span[contains(text(),'Pagina')]");

    // ---- Navigation ----

    public AuditLogPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(PageTitle);
        return this;
    }

    // ---- Filters ----

    public AuditLogPage SelectType(string visibleText)
    {
        var select = new SelectElement(WaitUntilVisible(TypeFilter));
        select.SelectByText(visibleText);
        WaitForTableUpdate();
        return this;
    }

    public AuditLogPage SetDate(string yyyyMmDd)
    {
        var el = WaitUntilVisible(DateFilter);
        el.Clear();
        el.SendKeys(yyyyMmDd);
        WaitForTableUpdate();
        return this;
    }

    public AuditLogPage SearchInDetails(string text)
    {
        var el = WaitUntilVisible(TextFilter);
        el.Clear();
        el.SendKeys(text);
        WaitForTableUpdate();
        return this;
    }

    // ---- Table ----

    public int GetRowCount()
    {
        return _driver.FindElements(TableRows).Count;
    }

    public IList<string> GetRowTexts()
    {
        return _driver.FindElements(TableRows)
                      .Select(r => r.Text)
                      .ToList();
    }

    public bool IsTableVisible()
    {
        return _driver.FindElements(AuditTable).Any(e => e.Displayed);
    }

    // ---- Pagination ----

    public AuditLogPage GoToNextPage()
    {
        var btn = WaitUntilClickable(NextPageButton);
        btn.Click();
        WaitForTableUpdate();
        return this;
    }

    public AuditLogPage GoToPreviousPage()
    {
        var btn = WaitUntilClickable(PreviousPageButton);
        btn.Click();
        WaitForTableUpdate();
        return this;
    }

    public string GetPageIndicatorText()
    {
        return WaitUntilVisible(PageIndicator).Text.Trim();
    }

    // ---- Loading & Error ----

    public bool IsLoadingVisible()
    {
        return _driver.FindElements(LoadingMessage).Any(e => e.Displayed);
    }

    public string GetErrorMessage()
    {
        var el = _driver.FindElements(ErrorMessage).FirstOrDefault();
        return el?.Text.Trim() ?? string.Empty;
    }
    public bool HasAuditWithDetails(string expectedText)
    {
        return GetRowTexts()
               .Any(rowText => rowText.Contains(expectedText, StringComparison.OrdinalIgnoreCase));
    }

    // ---- Helpers ----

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

    private void WaitForTableUpdate()
    {
        _wait.Until(driver =>
            driver.FindElements(TableRows).Count >= 0
        );
    }
}
