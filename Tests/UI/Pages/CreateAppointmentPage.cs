using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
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
    private By SpecialismSelectText => By.XPath("//label[@for='Specialist']");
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
    private By ReviewSpecialist => By.XPath("//p[normalize-space()='Uw specialist']/following-sibling::p[1]");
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

        ClickOutside();
        return this;
    }

    public string ? GetSelectedSpecialism()
    {
        if (!_driver.FindElements(SpecialismSelectText).Any())
            throw new InvalidOperationException("Specialism label element not found.");
        var el = _driver.FindElements(SpecialismSelectText).FirstOrDefault();
        var elementText = el == null || !el.Displayed ? null : el.Text.Trim();
        var specialism = elementText.Split('|').LastOrDefault()?.Trim();
        return specialism;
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

        // Reuse generic selection helper that dispatches change
        SelectOptionByIndexSkippingPlaceholders(SpecialistSelect, 0);

        // Verify selection applied
        _wait.Until(driver =>
        {
            try
            {
                var el = driver.FindElements(SpecialistSelect).FirstOrDefault();
                if (el == null) return false;
                var sel = new SelectElement(el);
                var selected = sel.SelectedOption;
                return selected != null && !string.IsNullOrEmpty(selected.GetAttribute("value"));
            }
            catch (StaleElementReferenceException) { return false; }
            catch { return false; }
        });

        ClickOutside();
        return this;
    }

    public string? GetReviewSpecialist()
    {
        var el = _driver.FindElements(ReviewSpecialist).FirstOrDefault();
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
            try
            {
                // if navigation left the create page, we're done
                if (!driver.Url.Contains("/appointments/create")) return true;

                // defensively check specialist select presence/displayed without letting a stale element bubble up
                var specEls = driver.FindElements(SpecialistSelect);
                foreach (var spec in specEls)
                {
                    try
                    {
                        if (spec.Displayed) return true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        // element got replaced - continue checking others
                        continue;
                    }
                    catch
                    {
                        // ignore other element-level issues and continue
                        continue;
                    }
                }

                // defensively check grid columns for display
                var cols = driver.FindElements(DaysGridColumns);
                foreach (var c in cols)
                {
                    try
                    {
                        if (c.Displayed) return true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        continue;
                    }
                    catch
                    {
                        continue;
                    }
                }

                return false;
            }
            catch
            {
                // guard the wait against unexpected driver-level exceptions
                return false;
            }
        });

        return this;
    }

    // ---- Time slot helpers ----

    // represents an available time slot with full date
    public sealed record TimeSlot(DateTime Date, string TimeRange, IWebElement Element);

    // returns the first available time slot found starting from the currently visible week.
    // If no slots in current week, advances week by clicking WeekNextButton up to maxWeeks and searches again.
    public TimeSlot? GetFirstAvailableTimeSlot(int maxWeeksToAdvance = 4)
    {
        // The week label contains month/year only — use a grid signature instead to detect week changes.
        string previousGridSig = GetGridSignature();

        for (int week = 0; week <= maxWeeksToAdvance; week++)
        {
            var slot = FindFirstAvailableSlotInCurrentWeek();
            if (slot != null) return slot;

            if (week == maxWeeksToAdvance) break;

            var nextBtn = _driver.FindElements(WeekNextButton).FirstOrDefault();
            if (nextBtn == null || !nextBtn.Enabled) break;

            nextBtn.Click();

            // wait for grid change (use slightly longer local wait)
            try
            {
                var localWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(8));
                localWait.Until(d => !string.Equals(GetGridSignature(), previousGridSig, StringComparison.Ordinal));
            }
            catch (WebDriverTimeoutException)
            {
                // if grid didn't change signficantly in time continue and try scanning anyway
            }

            previousGridSig = GetGridSignature();
        }

        return null;
    }

    // creates a compact signature of the visible grid (column day numbers + slot counts).
    // This is resilient to month/year label granularity and detects real grid refreshes.
    private string GetGridSignature()
    {
        try
        {
            var cols = _driver.FindElements(DaysGridColumns).Where(c => c.Displayed).ToList();
            if (!cols.Any()) return string.Empty;

            var parts = new List<string>(cols.Count);
            foreach (var c in cols)
            {
                // prefer data-date attribute when available (more precise)
                var dateAttr = c.GetAttribute("data-date") ?? string.Empty;

                // get day number from header span as fallback
                var daySpan = c.FindElements(By.CssSelector(".bg-red-700 span")).ElementAtOrDefault(1);
                var dayText = daySpan?.Text?.Trim() ?? string.Empty;

                // count of visible time-slot elements in column
                var slotCount = c.FindElements(TimeSlotWithinColumn).Count(s => s.Displayed);

                parts.Add($"{dateAttr}|{dayText}|{slotCount}");
            }

            return string.Join(";", parts);
        }
        catch
        {
            return string.Empty;
        }
    }

    private TimeSlot? FindFirstAvailableSlotInCurrentWeek()
    {
        // We attempt to derive a date for each column using data-date (if present) or fallback to week label + day number.
        var weekLabelEl = _driver.FindElements(WeekLabel).FirstOrDefault();
        var weekLabelText = weekLabelEl != null && weekLabelEl.Displayed ? weekLabelEl.Text?.Trim() ?? string.Empty : string.Empty;

        var columns = _driver.FindElements(DaysGridColumns)
                             .Where(c => c.Displayed)
                             .ToList();

        foreach (var col in columns)
        {
            try
            {
                // try data-date attribute first (expected when front-end sets a normalized date)
                var dataDate = col.GetAttribute("data-date");
                DateTime colDate;
                if (!string.IsNullOrEmpty(dataDate) && DateTime.TryParse(dataDate, out var parsed))
                {
                    colDate = parsed.Date;
                }
                else
                {
                    // fallback: read day number from header
                    var headerSpans = col.FindElements(By.CssSelector(".bg-red-700 span")).ToList();
                    var dayNumberText = headerSpans.ElementAtOrDefault(1)?.Text?.Trim();
                    if (string.IsNullOrEmpty(dayNumberText)) continue;
                    if (!int.TryParse(dayNumberText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dayNumber)) continue;

                    // derive month/year from week label (best-effort)
                    int month = DateTime.Now.Month;
                    int year = DateTime.Now.Year;
                    if (!string.IsNullOrEmpty(weekLabelText))
                    {
                        var parts = weekLabelText.Split('/');
                        if (parts.Length >= 2)
                        {
                            var monthName = parts[0].Trim().ToLowerInvariant();
                            month = MonthNameToNumber(monthName) ?? month;
                            if (!int.TryParse(parts[1].Trim(), out year)) year = year;
                        }
                    }

                    try { colDate = new DateTime(year, month, dayNumber); }
                    catch { colDate = DateTime.Now.Date; }
                }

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

                    return new TimeSlot(colDate, timeText, slot);
                }
            }
            catch (StaleElementReferenceException)
            {
                // element re-rendered — skip this column
            }
        }

        return null;
    }

    public CreateAppointmentPage SelectTimeSlot(TimeSlot slot)
    {
        if (slot == null) throw new ArgumentNullException(nameof(slot));

        // attempt to click the provided element; if it is stale/re-rendered, re-find it by date/time
        try
        {
            ClickElementReliable(slot.Element);
        }
        catch (StaleElementReferenceException)
        {
            var fresh = FindSlotElement(slot.Date, slot.TimeRange);
            if (fresh == null) throw;
            ClickElementReliable(fresh);
        }
        catch (ElementClickInterceptedException)
        {
            // try JS click fallback on a fresh element
            var fresh = FindSlotElement(slot.Date, slot.TimeRange) ?? slot.Element;
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", fresh);
        }

        // wait for review container to appear
        WaitUntilVisible(ReviewContainer);
        return this;
    }

    // reliable click helper: scrolls, attempts Actions click, native click, JS click, and dispatches mouse events if needed.
    private void ClickElementReliable(IWebElement el)
    {
        if (el == null) throw new ArgumentNullException(nameof(el));

        // bring into view
        try { ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center', inline:'center'});", el); } catch { }

        // small polling attempts
        var attempts = 3;
        var lastEx = (Exception?)null;

        for (int i = 0; i < attempts; i++)
        {
            try
            {
                // try Actions move+click first (handles some overlay cases)
                try
                {
                    new Actions(_driver).MoveToElement(el).Click().Perform();
                }
                catch
                {
                    // fall back to native click
                    el.Click();
                }

                // brief wait to let click take effect
                var succeeded = _wait.Until(d =>
                {
                    // heuristics: if review container appears quickly the click likely worked
                    var review = d.FindElements(ReviewContainer).FirstOrDefault();
                    return review != null && review.Displayed;
                });

                if (succeeded) return;
            }
            catch (Exception ex)
            {
                lastEx = ex;
                // try JS click and dispatch mouse events
                try
                {
                    var js = @"
                        var el = arguments[0];
                        try {
                            el.dispatchEvent(new MouseEvent('mousedown', {bubbles:true}));
                            el.dispatchEvent(new MouseEvent('mouseup', {bubbles:true}));
                            el.dispatchEvent(new MouseEvent('click', {bubbles:true}));
                            return true;
                        } catch(e) { return false; }
                    ";
                    ((IJavaScriptExecutor)_driver).ExecuteScript(js, el);
                    // short pause then check review container
                    Thread.Sleep(150);
                    var review = _driver.FindElements(ReviewContainer).FirstOrDefault();
                    if (review != null && review.Displayed) return;
                }
                catch
                {
                    // ignore and retry
                }

                // final minor backoff before retrying
                Thread.Sleep(150);
            }
        }

        // if we get here, no attempts succeeded
        throw new InvalidOperationException("Unable to click timeslot element reliably.", lastEx);
    }

    // helper that finds a slot element by matching date and time text in the currently rendered grid
    private IWebElement? FindSlotElement(DateTime date, string timeRange)
    {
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

                // derive date from current week label/month/year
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

                DateTime colDate;
                try { colDate = new DateTime(year, month, dayNumber); }
                catch { continue; }

                if (colDate.Date != date.Date) continue;

                var slots = col.FindElements(TimeSlotWithinColumn)
                               .Where(s => s.Displayed)
                               .ToList();

                foreach (var s in slots)
                {
                    var text = s.Text?.Trim() ?? string.Empty;
                    if (string.Equals(NormalizeTimeText(text), NormalizeTimeText(timeRange), StringComparison.OrdinalIgnoreCase))
                    {
                        return s;
                    }
                }
            }
            catch (StaleElementReferenceException) { }
        }

        return null;
    }

    private static string NormalizeTimeText(string t) => t?.Replace("\u00A0", " ").Trim() ?? string.Empty;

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

    public string? SpecialismToSpecialist(string specialism)
    {
        return specialism switch
        {
            "Algemeen" => "Josephine Dalstra",
            "Cardiologie" => "I.T.A Janssen",
            "Dermatologie" => "R.W.A Janssens",
            "Longgeneeskunde" => "H van Bergeijk",
            "Oogheelkunde" => "C.A.E Hooimeijer-Eenhorst",
            "KNO" => "E.A van Beeck Calkoen",
            "Orthopedie" => "D.J van Doeselaar",
            "Psychiatrie" => "A.H van Bergen-van der Lande",
            "Chirurgie" => "R.S.A Goedegebuure",
            "Radiologie" => "I.M van Vuuren-van Dop",
            "Laboratoriumgeneeskunde" => "P.J.A. Haas",
            "Revalidatiegeneeskunde" => "L.J Corporaal",
            _ => null
        };
    }
}
