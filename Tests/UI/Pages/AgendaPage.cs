using AngleSharp.Media.Dom;
using Humanizer;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace project_heelmeesters.Tests.UI.Pages;

public class AgendaPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public AgendaPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
    }

    public string Url => "http://localhost:55050/agenda";

    // ---- Locators ----
    private By Agenda => By.Id("agenda");
    private By WeekForwardButton => By.CssSelector("[title='Next week']");
    private By WeekBackwardButton => By.CssSelector("[title='Previous week']");
    private By Appointments => By.CssSelector(".fc-event-main");
    private By WeekHeaderCells => By.CssSelector("th[role='columnheader'][data-date]");  // find header cells with dates

    // ---- Navigation ----
    public AgendaPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);

        ((IJavaScriptExecutor)_driver).ExecuteScript(@"
            Date = class extends Date {
                constructor() { super(); return new Date('2026-02-15T10:00:00'); }
                static now() { return new Date('2026-02-15T10:00:00').getTime(); }
            }
        ");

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
        _driver.FindElement(WeekForwardButton).Click();
        _wait.Until(driver => !GetHeaderDates().SequenceEqual(before));
        // ensure agenda container is visible after navigation
        WaitUntilVisible(Agenda);
        return this;
    }

    public AgendaPage WeekBackward()
    {
        var before = GetHeaderDates();
        _driver.FindElement(WeekBackwardButton).Click();
        _wait.Until(driver => !GetHeaderDates().SequenceEqual(before));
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

    // ---- Helpers ----
    // represents an appointment with date, time, specialism, specialist and treatment
    public sealed record Appointment(DateTime Date, string TimeRange, string Specialism, string Specialist, string Treatment);

    // parses an appointment from a web element
    public Appointment ParseAppointment(IWebElement element)
    {
        // click the appointment to open the details popup
        element.Click();

        // wait for the details popup to appear
        var popup = _wait.Until(driver =>
        {
            var candidates = driver.FindElements(By.CssSelector("div.flex.flex-col"))
                                   .Where(e => e.Displayed)
                                   .ToList();
            if (!candidates.Any()) return null;
            // pick the first candidate that looks like an appointment details block
            foreach (var c in candidates)
            {
                var hasTime = c.FindElements(By.CssSelector("p.text-sm")).Any();
                var hasBold = c.FindElements(By.CssSelector("p.font-semibold.text-base")).Count >= 1;
                var hasSpecialism = c.FindElements(By.CssSelector("p.text-gray-400")).Any();
                if (hasTime && hasBold)
                {
                    return c;
                }
            }
            return null;
        });

        if (popup == null)
        {
            throw new InvalidOperationException("Appointment details popup did not appear after clicking the appointment.");
        }

        // extract fields from the popup
        var timeText = popup.FindElements(By.CssSelector("p.text-sm")).FirstOrDefault()?.Text?.Trim() ?? string.Empty;

        var boldPars = popup.FindElements(By.CssSelector("p.font-semibold.text-base")).ToList();
        string specialist = string.Empty;
        string treatment = string.Empty;
        if (boldPars.Count >= 1)
        {
            // expected example: "Afspraak met H van Bergeijk"
            var first = boldPars[0].Text?.Trim() ?? string.Empty;
            if (first.StartsWith("Afspraak met", StringComparison.OrdinalIgnoreCase))
            {
                specialist = first.Substring("Afspraak met".Length).Trim();
            }
            else
            {
                specialist = first;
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
        if (!string.IsNullOrEmpty(dateAttr))
        {
            if (!DateTime.TryParse(dateAttr, out date))
            {
                // fallback: attempt ISO parse
                DateTime.TryParse(dateAttr, null, System.Globalization.DateTimeStyles.AssumeLocal, out date);
            }
        }

        return new Appointment(date, timeText, specialism, specialist, treatment);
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


}