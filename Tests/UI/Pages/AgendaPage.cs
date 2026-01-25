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

    public string Url => "http://localhost:8080/agenda";

    // ---- Locators ----
    private By Agenda => By.Id("agenda");
    private By WeekForwardButton => By.CssSelector("[title='Next week']");
    private By WeekBackwardButton => By.CssSelector("[title='Previous week']");
    private By Appointments => By.CssSelector(".fc-event-main");
    private By WeekHeaderCells => By.CssSelector("th[role='columnheader'][data-date]");  // find header cells with dates
    private By EventPopup => By.Id("selectedEvent");
    private By CompleteAppointmentButton =>
        By.XPath("//button[normalize-space()='Afronden']");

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

    public AgendaPage ClickCompleteInPopup()
    {
        // wait until popup is visible
        var popup = _wait.Until(driver =>
        {
            var el = driver.FindElements(EventPopup).FirstOrDefault();
            return (el != null && el.Displayed) ? el : null;
        });

        if (popup == null)
        {
            throw new InvalidOperationException("Appointment popup did not appear.");
        }

        // find and click the Afronden button inside the popup
        var completeButton = popup.FindElement(CompleteAppointmentButton);
        completeButton.Click();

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


}