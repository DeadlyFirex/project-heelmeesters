using AngleSharp.Media.Dom;
using Humanizer;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools;
using OpenQA.Selenium.Support.UI;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OpenQA.Selenium.Chrome;

namespace project_heelmeesters.Tests.UI.Pages;

public class AgendaPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public AgendaPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/agenda";

    // ---- Locators ----
    private By Agenda => By.Id("agenda");
    private By WeekForwardButton => By.CssSelector("[title='Next week']");
    private By WeekBackwardButton => By.CssSelector("[title='Previous week']");
    private By Appointments => By.CssSelector(".fc-event-main");
    private By WeekHeaderCells => By.CssSelector("th[role='columnheader'][data-date]");  // find header cells with dates
    private By EventPopup => By.Id("selectedEvent");
    private By MonthHeader => By.Id("fc-dom-1");

    // ---- Navigation ----
    public AgendaPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(Agenda);
        return this;
    }

    public AgendaPage GoToWithoutWait()
    {
        _driver.Navigate().GoToUrl(Url);
        return this;
    }

    // ---- Interactions ----
    public AgendaPage WeekForward()
    {
        var before = GetHeaderDates();
        var beforeSig = GetAppointmentsSignature();

        _driver.FindElement(WeekForwardButton).Click();

        // wait until header dates change (existing behaviour)
        _wait.Until(driver => !GetHeaderDates().SequenceEqual(before));

        // wait for appointments to re-render (signature change) — tolerate timeout and proceed
        try
        {
            var localWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(6));
            localWait.Until(d => !string.Equals(GetAppointmentsSignature(), beforeSig, StringComparison.Ordinal));
        }
        catch (WebDriverTimeoutException)
        {
            // allow test to continue if signature didn't change within timeout — avoids hard failures
        }

        // ensure agenda container is visible after navigation
        WaitUntilVisible(Agenda);
        return this;
    }

    public AgendaPage WeekBackward()
    {
        var before = GetHeaderDates();
        var beforeSig = GetAppointmentsSignature();

        _driver.FindElement(WeekBackwardButton).Click();

        _wait.Until(driver => !GetHeaderDates().SequenceEqual(before));

        try
        {
            var localWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(6));
            localWait.Until(d => !string.Equals(GetAppointmentsSignature(), beforeSig, StringComparison.Ordinal));
        }
        catch (WebDriverTimeoutException)
        {
        }

        // ensure agenda container is visible after navigation
        WaitUntilVisible(Agenda);
        return this;
    }

    public AgendaPage SelectAppointment(string isoDate, string timeRange)
    {
        var appts = GetAppointments();
        var match = appts.FirstOrDefault(e =>
        {
            var d = e.GetAttribute("data-date") ?? string.Empty;
            if (string.IsNullOrEmpty(d)) return false;
            if (!string.Equals(d, isoDate, StringComparison.Ordinal)) return false;
            var timeEl = e.FindElements(By.CssSelector(".fc-event-time")).FirstOrDefault();
            var text = timeEl?.Text?.Trim() ?? string.Empty;
            return string.Equals(text, timeRange, StringComparison.Ordinal);
        });

        if (match == null)
        {
            throw new InvalidOperationException($"No appointment found for {isoDate} at '{timeRange}'.");
        }

        match.Click();
        return this;
    }

    public AgendaPage NavigateToMonthAndDay(string day, string month, string year)
    {
        var maxAttempts = 52; // plenty of weeks to traverse months

        for (var i = 0; i < maxAttempts; i++)
        {
            // Check if the desired day is visible in the current week grid
            var weekHeaderCells = _driver.FindElements(WeekHeaderCells)
                                     .FirstOrDefault(el => el.Displayed);

            var daySpan = weekHeaderCells?.FindElements(By.XPath($"//a[contains(@aria-label, '{day} {month} {year}')]")).FirstOrDefault();
            if (daySpan != null)
            {
                return this; // found the day 
            }

            // Click next week and continue searching
            var nextButton = _driver.FindElement(WeekForwardButton);

            if (nextButton == null)
            {
                throw new Exception($"Cannot navigate further to find day {day} {month} {year}.");
            }

            nextButton.Click();
            //((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'smooth',block:'center'});", nextButton);
            //((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", nextButton);
            System.Threading.Thread.Sleep(200);
        }

        throw new Exception($"Could not find day {day} {month} {year} after {maxAttempts} steps");
    }

    public AgendaPage FindAppointmentOnDate(string day, string month, string year, string timeRange)
    {
        var isoDate = DateTime.Parse($"{year}-{month}-{day}").ToString("yyyy-MM-dd");
        var dayColumn = _driver.FindElement(By.XPath($"//td[contains(@data-date, '{isoDate}')]"));

        var appointment = dayColumn.FindElements(By.XPath($".//div[contains(@class, 'fc-event-main') and .//div[contains(@class, 'fc-event-time') and text()='{timeRange}']]")).FirstOrDefault();
        return this;
    }

    // ---- Helpers ----
    // represents an appointment with date, time, specialism, specialist and treatment
    public sealed record Appointment(DateTime Date, string TimeRange, string Specialism, string Accomplice, string Treatment);

    // parses an appointment from a web element
    public Appointment ParseAppointment(IWebElement element)
    {
        // click the appointment to open the details popup
        element.Click();

        // wait for the details popup to appear
        var popup = _driver.FindElement(EventPopup);

        if (popup == null)
        {
            throw new InvalidOperationException("Appointment details popup did not appear after clicking the appointment.");
        }

        // extract fields from the popup
        var timeText = popup.FindElements(By.CssSelector("p.text-sm")).FirstOrDefault()?.Text?.Trim() ?? string.Empty;

        var boldPars = popup.FindElements(By.CssSelector("p.font-semibold.text-base")).ToList();
        string accomplice = string.Empty;
        string treatment = string.Empty;
        if (boldPars.Count >= 1)
        {
            // expected example: "Afspraak met H van Bergeijk"
            var first = boldPars[0].Text?.Trim() ?? string.Empty;
            if (first.StartsWith("Afspraak met", StringComparison.OrdinalIgnoreCase))
            {
                accomplice = first.Substring("Afspraak met".Length).Trim();
            }
            else
            {
                accomplice = first;
            }
        }

        if (boldPars.Count >= 2)
        {
            treatment = boldPars[1].Text?.Trim() ?? string.Empty;
        }

        var specialism = popup.FindElements(By.CssSelector("p.text-gray-400")).FirstOrDefault()?.Text?.Trim() ?? string.Empty;

        // derive date from the appointment element's data-date attribute if available
        DateTime date = DateTime.MinValue;
        var dateAttr = element.GetAttribute("data-date");

        if (string.IsNullOrEmpty(dateAttr))
        {
            var parentWithDate = element.FindElement(By.XPath("ancestor::*[@data-date]"));
            if (parentWithDate != null)
            {
                dateAttr = parentWithDate.GetAttribute("data-date");
            }
        }

        if (!string.IsNullOrEmpty(dateAttr))
        {
            if (!DateTime.TryParse(dateAttr, out date))
            {
                // fallback: attempt ISO parse
                DateTime.TryParse(dateAttr, null, System.Globalization.DateTimeStyles.AssumeLocal, out date);
            }
        }

        return new Appointment(date, timeText, specialism, accomplice, treatment);
    }

    public IReadOnlyCollection<IWebElement> GetAppointments()
    {
        return _driver.FindElements(Appointments);
    }

    public List<string> GetHeaderDates()
    {
        return _driver.FindElements(WeekHeaderCells)
                      .Where(e => e.Displayed)
                      .Select(e => e.GetAttribute("data-date") ?? string.Empty)
                      .ToList();
    }

    private IWebElement WaitUntilVisible(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElements(locator).FirstOrDefault();
            return (el != null && el.Displayed) ? el : null;
        });
    }

    // return a compact signature of currently visible appointments to detect re-rendering
    private string GetAppointmentsSignature()
    {
        try
        {
            var appts = _driver.FindElements(Appointments)
                               .Where(e => e.Displayed)
                               .ToList();

            if (!appts.Any()) return string.Empty;

            var parts = appts.Select(a =>
            {
                var date = a.GetAttribute("data-date") ?? string.Empty;
                var time = a.FindElements(By.CssSelector(".fc-event-time")).FirstOrDefault()?.Text?.Trim() ?? string.Empty;
                var title = a.Text?.Trim() ?? string.Empty;
                return $"{date}|{time}|{title}";
            }).ToArray();

            return string.Join(";", parts);
        }
        catch
        {
            return string.Empty;
        }
    }
}