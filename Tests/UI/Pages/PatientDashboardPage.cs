using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace project_heelmeesters.Tests.UI.Pages;
public class PatientDashboardPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public PatientDashboardPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/patient/dashboard";

    // ---- Locators ----
    private By HeaderTitle => By.CssSelector("header h1");
    private By LogoutButton => By.XPath("//header//button[normalize-space()='Log uit']");
    private By MyAgendaNavButton => By.XPath("//nav//button[normalize-space()='Mijn agenda']");
    private By CreateAppointmentNavButton => By.XPath("//nav//button[normalize-space()='Afspraak maken']");

    private By AppointmentsTableRows => By.CssSelector("main table tbody tr");
    private By NoAppointmentsMessage => By.XPath("//*[contains(normalize-space(.), 'Geen afspraken') or contains(normalize-space(.), 'no appointments')]");

    // ---- Navigation ----
    public PatientDashboardPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(HeaderTitle);
        return this;
    }

    // ---- Actions ----
    public PatientDashboardPage OpenMyAgenda()
    {
        WaitUntilClickable(MyAgendaNavButton).Click();
        return this;
    }

    public PatientDashboardPage OpenCreateAppointment()
    {
        WaitUntilClickable(CreateAppointmentNavButton).Click();
        return this;
    }

    // ---- Result helpers ----
    public int GetAppointmentsCount()
    {
        return _driver.FindElements(AppointmentsTableRows).Count;
    }

    public string? GetNoAppointmentsMessageText()
    {
        var el = _driver.FindElements(NoAppointmentsMessage).FirstOrDefault();
        return el != null && el.Displayed ? el.Text.Trim() : null;
    }

    public List<PatientAppointmentRow> GetAppointments()
    {
        var rows = _driver.FindElements(AppointmentsTableRows)
                          .Where(r => r.Displayed)
                          .ToList();

        var result = new List<PatientAppointmentRow>(rows.Count);
        foreach (var row in rows)
        {
            try
            {
                var cells = row.FindElements(By.CssSelector("td")).ToList();
                var title = cells.ElementAtOrDefault(0)?.Text?.Trim() ?? string.Empty;
                var specialist = cells.ElementAtOrDefault(1)?.Text?.Trim() ?? string.Empty;
                var dateText = cells.ElementAtOrDefault(2)?.Text?.Trim() ?? string.Empty;
                var timeText = cells.ElementAtOrDefault(3)?.Text?.Trim() ?? string.Empty;

                DateTime date = DateTime.MinValue;
                // accept common formats like "12-1-2026" or "12-01-2026"
                var formats = new[] { "d-M-yyyy", "dd-MM-yyyy", "d-M-yy", "dd-MM-yy" };
                if (!DateTime.TryParseExact(dateText, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    // fallback parse
                    DateTime.TryParse(dateText, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out date);
                }

                result.Add(new PatientAppointmentRow(title, specialist, date, timeText, row));
            }
            catch (StaleElementReferenceException)
            {
                // skip if row went stale
            }
        }

        return result;
    }

    public bool HasAppointment(string title, string specialist, DateTime date, string timeRange)
    {
        var appts = GetAppointments();
        return appts.Any(a =>
            string.Equals(a.Title, title, StringComparison.OrdinalIgnoreCase)
            && string.Equals(a.Specialist, specialist, StringComparison.OrdinalIgnoreCase)
            && a.Date.Date == date.Date
            && string.Equals(a.TimeRange, timeRange, StringComparison.OrdinalIgnoreCase));
    }

    // ---- Helpers ----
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

    // ---- DTO ----
    public sealed record PatientAppointmentRow(
        string Title,
        string Specialist,
        DateTime Date,
        string TimeRange,
        IWebElement RowElement);
}