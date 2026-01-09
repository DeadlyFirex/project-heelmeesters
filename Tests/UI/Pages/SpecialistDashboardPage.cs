using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace project_heelmeesters.Tests.UI.Pages;
public class SpecialistDashboardPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public SpecialistDashboardPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/specialist/dashboard";

    // ---- Locators ----
    private By HeaderTitle => By.CssSelector("header h1");
    private By LogoutButton => By.XPath("//header//button[normalize-space()='Log uit']");
    private By AgendaButton => By.XPath("//main//button[.//h3[normalize-space()='Agenda']]");
    private By DossiersButton => By.XPath("//main//button[.//h3[normalize-space()='Dossiers']]");
    private By TreatmentButton => By.XPath("//main//button[.//h3[normalize-space()='Behandelingen']]");

    // ---- Navigation ----
    public SpecialistDashboardPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(HeaderTitle);
        return this;
    }

    // ---- Checks ----
    public bool IsAtDashboard()
    {
        var el = _driver.FindElements(HeaderTitle).FirstOrDefault();
        return el != null && el.Displayed && el.Text?.Trim().Contains("Specialist", StringComparison.OrdinalIgnoreCase) == true;
    }

    public string GetDashboardTitle()
    {
        var el = _driver.FindElements(HeaderTitle).FirstOrDefault();
        return el != null && el.Displayed ? el.Text.Trim() : string.Empty;
    }

    public bool IsAgendaVisible() => IsElementVisible(AgendaButton);
    public bool IsDossiersVisible() => IsElementVisible(DossiersButton);
    public bool IsTreatmentsVisible() => IsElementVisible(TreatmentButton);

    // ---- Actions ----
    public SpecialistDashboardPage OpenAgenda()
    {
        WaitUntilClickable(AgendaButton).Click();
        return this;
    }

    public SpecialistDashboardPage OpenDossiers()
    {
        WaitUntilClickable(DossiersButton).Click();
        return this;
    }

    public SpecialistDashboardPage OpenTreatments()
    {
        WaitUntilClickable(TreatmentButton).Click();
        return this;
    }

    public SpecialistDashboardPage Logout()
    {
        WaitUntilClickable(LogoutButton).Click();
        return this;
    }

    // ---- Helpers ----
    private bool IsElementVisible(By locator)
    {
        var el = _driver.FindElements(locator).FirstOrDefault();
        return el != null && el.Displayed;
    }

    private IWebElement WaitUntilVisible(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElements(locator).FirstOrDefault();
            return (el != null && el.Displayed) ? el : null;
        });
    }

    private IWebElement WaitUntilClickable(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElements(locator).FirstOrDefault();
            return (el != null && el.Displayed && el.Enabled) ? el : null;
        });
    }
}
