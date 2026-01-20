using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace project_heelmeesters.Tests.UI.Pages;

public class PatientsPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public PatientsPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/patients";

    // ---- Locators ----
    private By PatientsTable => By.CssSelector("table.table-auto");
    private By ViewResultsButton(int patientId) => By.CssSelector($"[data-testid='btn-view-results-{patientId}']");
    private By ViewMedicalRecordButton(int patientId) => By.CssSelector($"[data-testid='btn-view-dossiers-{patientId}']");

    // ---- Navigation ----
    public PatientsPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(PatientsTable);
        return this;
    }

    // ---- Interactions ----
    public PatientsPage ClickViewResults(int patientId)
    {
        var btn = WaitUntilClickable(ViewResultsButton(patientId));
        btn.Click();
        return this;
    }

    public PatientsPage ClickViewMedicalRecord(int patientId)
    {
        var btn = WaitUntilClickable(ViewMedicalRecordButton(patientId));
        btn.Click();
        return this;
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
}