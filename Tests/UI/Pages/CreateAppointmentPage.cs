using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace project_heelmeesters.Tests.UI.Pages;

public class CreateAppointmentPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public CreateAppointmentPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    // URL used by tests
    public string Url => "http://localhost:55050/appointments/create";

    // ---- Locators ----
    private By HeaderTitle => By.CssSelector("header h1");
    private By LogoutButton => By.XPath("//header//button[normalize-space()='Log uit']");

    private By BackButton => By.XPath("//button[normalize-space()='Terug']");
    private By ReferralSelect => By.Id("Referral");
    private By SpecialistSelect => By.Id("Specialist");
    private By NextButton => By.XPath("//button[normalize-space()='Volgende']");

    // Week navigation + label
    private By WeekPrevButton => By.XPath("//button[normalize-space()='Vorige week']");
    private By WeekNextButton => By.XPath("//button[normalize-space()='Volgende week']");
    private By WeekLabel => By.CssSelector("div.bg-red-50 p.text-red-900");

    // Grid of day columns and their times
    private By DaysGridColumns => By.CssSelector(".grid.grid-cols-5 > div");
    private By TimeSlotWithinColumn => By.CssSelector("div > .p-1.rounded.mb-1");

    // Review / confirmation locators
    private By ReviewContainer => By.XPath("//p[contains(., 'Uw datum') or contains(., 'De afspraak is voor')]");
    private By SuccessMessage => By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'), 'afspraak') or contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'), 'bevestig') or @role='alert']");

    // ---- Navigation ----
    public CreateAppointmentPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(HeaderTitle);
        return this;
    }

    // ---- Referral / specialist interactions ----

    public List<string> GetReferralOptionsText(int timeoutSeconds = 5)
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
        var el = wait.Until(driver =>
        {
            var e = driver.FindElements(ReferralSelect).FirstOrDefault();
            if (e == null || !e.Displayed) return null;

            var select = new SelectElement(e);
            // alleen opties met value en tekst
            return select.Options.Any(o => !string.IsNullOrEmpty(o.GetAttribute("value")) && !string.IsNullOrEmpty(o.Text)) ? e : null;
        });

        if (el == null) return new List<string>();

        var selectEl = new SelectElement(el);

        return selectEl.Options
                       .Where(o => !string.IsNullOrEmpty(o.GetAttribute("value")) && !string.IsNullOrEmpty(o.Text))
                       .Select(o => o.Text.Trim())
                       .ToList();
    }

    public CreateAppointmentPage SelectFirstReferral()
    {
        var el = WaitUntilVisible(ReferralSelect);
        var select = new SelectElement(el);
        var opt = select.Options.FirstOrDefault(o => !string.IsNullOrEmpty(o.GetAttribute("value")));
        if (opt == null) throw new InvalidOperationException("No selectable referral option available.");
        select.SelectByValue(opt.GetAttribute("value"));
        return this;
    }

    public CreateAppointmentPage SelectFirstSpecialist()
    {
        var el = WaitUntilVisible(SpecialistSelect);
        var select = new SelectElement(el);
        var opt = select.Options.FirstOrDefault(o => !string.IsNullOrEmpty(o.GetAttribute("value")));
        if (opt == null) throw new InvalidOperationException("No selectable specialist option available.");
        select.SelectByValue(opt.GetAttribute("value"));
        return this;
    }

    public bool IsNextEnabled()
    {
        var el = _driver.FindElements(NextButton).FirstOrDefault();
        return el != null && el.Displayed && el.Enabled;
    }

    public CreateAppointmentPage ClickNext()
    {
        var btn = WaitUntilClickable(NextButton);
        btn.Click();

        // wait until either specialist select appears or the time-slot grid appears or URL changes
        _wait.Until(driver =>
        {
            if (!driver.Url.Contains("/appointments/create")) return true;
            var spec = driver.FindElements(SpecialistSelect).FirstOrDefault();
            if (spec != null && spec.Displayed) return true;
            var cols = driver.FindElements(DaysGridColumns).FirstOrDefault();
            if (cols != null && cols.Displayed) return true;
            return false;
        });

        return this;
    }

    // ---- Time slot helpers ----

    // represents an available time slot with full date
    public sealed record TimeSlot(DateTime Date, string TimeRange, IWebElement Element);

    // returns the first available time slot found in the grid, or null if none available
    public TimeSlot? GetFirstAvailableTimeSlot()
    {
        // Read week month and year from label (format: "januari / 2026")
        var weekLabelEl = _driver.FindElements(WeekLabel).FirstOrDefault();
        int year = DateTime.Now.Year;
        int month = DateTime.Now.Month;
        if (weekLabelEl != null && weekLabelEl.Displayed)
        {
            var txt = weekLabelEl.Text?.Trim() ?? string.Empty;
            var parts = txt.Split('/');
            if (parts.Length >= 2)
            {
                var monthName = parts[0].Trim().ToLowerInvariant();
                var yearText = parts[1].Trim();
                month = MonthNameToNumber(monthName) ?? month;
                if (!int.TryParse(yearText, out year))
                {
                    year = DateTime.Now.Year;
                }
            }
        }

        var columns = _driver.FindElements(DaysGridColumns)
                             .Where(c => c.Displayed)
                             .ToList();

        foreach (var col in columns)
        {
            try
            {
                // read day number from column header (second span)
                var headerSpans = col.FindElements(By.CssSelector(".bg-red-700 span")).ToList();
                var dayNumberText = headerSpans.ElementAtOrDefault(1)?.Text?.Trim();
                if (string.IsNullOrEmpty(dayNumberText)) continue;
                if (!int.TryParse(dayNumberText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dayNumber)) continue;

                // find time slot elements in this column that are NOT disabled (don't have pointer-events-none or cursor-not-allowed)
                var slots = col.FindElements(TimeSlotWithinColumn)
                               .Where(s => s.Displayed)
                               .ToList();

                foreach (var slot in slots)
                {
                    var cls = slot.GetAttribute("class") ?? string.Empty;
                    if (cls.Contains("pointer-events-none") || cls.Contains("cursor-not-allowed") || cls.Contains("text-gray-400") || cls.Contains("bg-gray-200"))
                    {
                        continue; // unavailable
                    }

                    var timeText = slot.Text?.Trim() ?? string.Empty;
                    if (string.IsNullOrEmpty(timeText)) continue;

                    // construct DateTime with derived year/month/day
                    DateTime date;
                    try
                    {
                        date = new DateTime(year, month, dayNumber);
                    }
                    catch
                    {
                        // fallback: use today's month/year with dayNumber
                        date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, Math.Min(dayNumber, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month)));
                    }

                    return new TimeSlot(date, timeText, slot);
                }
            }
            catch (StaleElementReferenceException)
            {
                // ignore and continue
            }
        }

        return null;
    }

    // select the given time slot (clicks the element) and wait for the review/confirmation UI to appear.
    public CreateAppointmentPage SelectTimeSlot(TimeSlot slot)
    {
        if (slot == null) throw new ArgumentNullException(nameof(slot));
        slot.Element.Click();

        // wait for review container to appear
        WaitUntilVisible(ReviewContainer);
        return this;
    }

    public List<string> GetAvailableTimeSlotsText()
    {
        var cols = _driver.FindElements(DaysGridColumns).Where(c => c.Displayed).ToList();
        var result = new List<string>();
        foreach (var col in cols)
        {
            var headerSpans = col.FindElements(By.CssSelector(".bg-red-700 span")).ToList();
            var dayName = headerSpans.ElementAtOrDefault(0)?.Text?.Trim() ?? string.Empty;
            var dayNumber = headerSpans.ElementAtOrDefault(1)?.Text?.Trim() ?? string.Empty;

            var slots = col.FindElements(TimeSlotWithinColumn)
                           .Where(s => s.Displayed)
                           .ToList();

            foreach (var slot in slots)
            {
                var cls = slot.GetAttribute("class") ?? string.Empty;
                if (cls.Contains("pointer-events-none") || cls.Contains("cursor-not-allowed") || cls.Contains("bg-gray-200"))
                {
                    continue;
                }
                var time = slot.Text?.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(time))
                {
                    result.Add($"{dayName} {dayNumber} {time}");
                }
            }
        }

        return result;
    }

    public CreateAppointmentPage ConfirmAppointment()
    {
        // tolerant confirm button locator
        var confirmBtn = _driver.FindElements(By.XPath("//button[contains(., 'Bevestig') or contains(., 'Bevestigen') or contains(., 'Bevestig afspraak') or contains(., 'Bevestig afspraak')]"))
                                .FirstOrDefault();
        if (confirmBtn == null) throw new InvalidOperationException("Confirm button not found.");
        if (!confirmBtn.Enabled) throw new InvalidOperationException("Confirm button is not enabled.");

        confirmBtn.Click();

        _wait.Until(driver =>
        {
            var success = driver.FindElements(SuccessMessage).FirstOrDefault();
            if (success != null && success.Displayed) return true;
            // or landing in patient agenda
            if (driver.Url.Contains("/patient/agenda") || driver.Url.Contains("/appointments")) return true;
            return false;
        });

        return this;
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

    private int? MonthNameToNumber(string monthNameLower)
    {
        return monthNameLower switch
        {
            "januari" => 1,
            "februari" => 2,
            "maart" => 3,
            "april" => 4,
            "mei" => 5,
            "juni" => 6,
            "juli" => 7,
            "augustus" => 8,
            "september" => 9,
            "oktober" => 10,
            "november" => 11,
            "december" => 12,
            _ => null
        };
    }
}
