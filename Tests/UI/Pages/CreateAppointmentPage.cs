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

    public List<string> GetReferralOptionsText()
    {
        return GetSelectOptionsText(ReferralSelect);
    }

    public CreateAppointmentPage SelectFirstReferral()
    {
        SelectOptionByIndexSkippingPlaceholders(ReferralSelect, 0);

        // dispatch change so frontend reacts quickly and specialist options populate
        DispatchChangeEvent(ReferralSelect);

        // wait for specialist options to populate (or timeout)
        _wait.Until(driver =>
        {
            try
            {
                var el = driver.FindElements(SpecialistSelect).FirstOrDefault();
                if (el == null || !el.Displayed) return false;
                return el.FindElements(By.TagName("option")).Any(o => !string.IsNullOrEmpty(o.GetAttribute("value")));
            }
            catch (StaleElementReferenceException) { return false; }
            catch { return false; }
        });

        // ensure any overlays are dismissed so next interactions aren't blocked
        ClickOutside();

        return this;
    }

    public List<string> GetSpecialistOptionsText()
    {
        return GetSelectOptionsText(SpecialistSelect);
    }

    public string? GetSelectedSpecialistText()
    {
        var el = _driver.FindElements(SpecialistSelect).FirstOrDefault();
        if (el == null) return null;
        try
        {
            var sel = new SelectElement(el);
            return sel.SelectedOption?.Text?.Trim();
        }
        catch
        {
            return null;
        }
    }

    public CreateAppointmentPage SelectFirstSpecialist()
    {
        // Wait until specialist select is visible and populated
        _wait.Until(driver =>
        {
            try
            {
                var el = driver.FindElements(SpecialistSelect).FirstOrDefault();
                return el != null && el.Displayed && el.FindElements(By.TagName("option")).Any(o => !string.IsNullOrEmpty(o.GetAttribute("value")));
            }
            catch (StaleElementReferenceException) { return false; }
            catch { return false; }
        });

        SelectOptionByIndexSkippingPlaceholders(SpecialistSelect, 0);

        // dispatch change for completeness
        DispatchChangeEvent(SpecialistSelect);

        // dismiss overlays/focus
        ClickOutside();

        return this;
    }

    public string? GetReviewSpecialist()
    {
        var el = _driver.FindElements(By.XPath("//p[normalize-space()='Uw specialist']/following-sibling::p[1]")).FirstOrDefault();
        return el != null && el.Displayed ? el.Text.Trim() : null;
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
                if (!int.TryParse(yearText, out year)) year = DateTime.Now.Year;
            }
        }

        var columns = _driver.FindElements(DaysGridColumns)
                             .Where(c => c.Displayed)
                             .ToList();

        foreach (var col in columns)
        {
            try
            {
                var headerSpans = col.FindElements(By.CssSelector(".bg-red-700 span")).ToList();
                var dayNumberText = headerSpans.ElementAtOrDefault(1)?.Text?.Trim();
                if (string.IsNullOrEmpty(dayNumberText)) continue;
                if (!int.TryParse(dayNumberText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dayNumber)) continue;

                var slots = col.FindElements(TimeSlotWithinColumn)
                               .Where(s => s.Displayed)
                               .ToList();

                foreach (var slot in slots)
                {
                    var cls = slot.GetAttribute("class") ?? string.Empty;
                    if (cls.Contains("pointer-events-none") || cls.Contains("cursor-not-allowed") || cls.Contains("text-gray-400") || cls.Contains("bg-gray-200"))
                    {
                        continue;
                    }

                    var timeText = slot.Text?.Trim() ?? string.Empty;
                    if (string.IsNullOrEmpty(timeText)) continue;

                    DateTime date;
                    try { date = new DateTime(year, month, dayNumber); }
                    catch { date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, Math.Min(dayNumber, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month))); }

                    return new TimeSlot(date, timeText, slot);
                }
            }
            catch (StaleElementReferenceException) { }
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
        var confirmBtn = _driver.FindElements(By.XPath("//button[contains(., 'Bevestig') or contains(., 'Bevestigen') or contains(., 'Bevestig afspraak')]"))
                                .FirstOrDefault();
        if (confirmBtn == null) throw new InvalidOperationException("Confirm button not found.");
        if (!confirmBtn.Enabled) throw new InvalidOperationException("Confirm button is not enabled.");

        confirmBtn.Click();

        _wait.Until(driver =>
        {
            var success = driver.FindElements(SuccessMessage).FirstOrDefault();
            if (success != null && success.Displayed) return true;
            if (driver.Url.Contains("/patient/agenda") || driver.Url.Contains("/appointments")) return true;
            return false;
        });

        return this;
    }

    // ---- Helpers ----

    private void SelectOptionByIndexSkippingPlaceholders(By selectLocator, int indexOfNonPlaceholder)
    {
        var selEl = WaitUntilVisible(selectLocator);

        // try to bring into view and click to help frameworks
        try { ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", selEl); } catch { }
        try { selEl.Click(); } catch { }

        var select = new SelectElement(selEl);

        var validOptions = select.Options
                                 .Where(o => o.Enabled && !string.IsNullOrEmpty(o.GetAttribute("value")))
                                 .ToList();

        if (!validOptions.Any()) throw new InvalidOperationException("No selectable options available for " + selectLocator);

        var option = validOptions.ElementAtOrDefault(indexOfNonPlaceholder);
        if (option == null) throw new ArgumentOutOfRangeException(nameof(indexOfNonPlaceholder));

        select.SelectByValue(option.GetAttribute("value"));

        // Dispatch events so frontend frameworks react
        DispatchChangeEvent(selectLocator);
    }

    private List<string> GetSelectOptionsText(By selectLocator)
    {
        var el = _driver.FindElements(selectLocator).FirstOrDefault();
        if (el == null) return new List<string>();

        return el.FindElements(By.TagName("option"))
                 .Select(o => o.Text?.Trim() ?? string.Empty)
                 .ToList();
    }

    private void DispatchChangeEvent(By elementLocator)
    {
        try
        {
            var el = _driver.FindElements(elementLocator).FirstOrDefault();
            if (el == null) return;
            var js = "var e = new Event('change', { bubbles: true }); arguments[0].dispatchEvent(e);";
            ((IJavaScriptExecutor)_driver).ExecuteScript(js, el);
        }
        catch { }
    }

    private void ClickOutside()
    {
        try
        {
            ((IJavaScriptExecutor)_driver).ExecuteScript("document.activeElement && document.activeElement.blur(); document.body.click();");
        }
        catch { }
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
