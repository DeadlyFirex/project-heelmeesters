using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace project_heelmeesters.Tests.UI.Pages;

public class AppointmentEditPage
{
    private IWebDriver _driver;
    private WebDriverWait _wait;

    public AppointmentEditPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // ---- Locators ----
    private By EditContainer => By.XPath("//div[contains(@class, 'flex flex-col items-center w-full p-6 gap-6')]");
    private By WeekNavigation => By.XPath("//div[contains(@class, 'flex items-center gap-4 mb-4')]");
    private By PrevWeekButton => By.XPath("//button[contains(text(), 'Vorige week')]");
    private By NextWeekButton => By.XPath("//button[contains(text(), 'Volgende week')]");
    private By MonthYearDisplay => By.XPath("//p[contains(@class, 'text-red-900 font-semibold')]");
    private By DaySlotGrid => By.XPath("//div[contains(@class, 'grid grid-cols-5 gap-3')]");
    private By ConfirmButton => By.XPath("//button[contains(text(), 'Bevestig wijziging')]");
    private By ConfirmationStep => By.XPath("//h3[contains(text(), 'Bevestig wijziging')]");

    // ---- Helper Method ----
    private IWebElement WaitUntilVisible(By locator)
    {
        return _wait.Until(d => d.FindElement(locator));
    }

    public bool IsEditFormVisible()
    {
        try
        {
            var element = _driver.FindElement(EditContainer);
            return element.Displayed;
        }
        catch
        {
            return false;
        }
    }

    public bool IsWeekNavigationVisible()
    {
        try
        {
            var element = _driver.FindElement(WeekNavigation);
            return element.Displayed;
        }
        catch
        {
            return false;
        }
    }

    public AppointmentEditPage ClickNextWeekUntilMonth(string monthName)
    {
        var weekNav = _driver.FindElement(WeekNavigation);
        if (weekNav == null)
        {
            throw new Exception("Week navigation is not visible");
        }
        var monthDisplay = _driver.FindElement(MonthYearDisplay);
        if (monthDisplay == null)
        {
            throw new Exception("Month-Year display is not visible");
        }

        // Wait for the week navigation to be visible
        WaitUntilVisible(WeekNavigation);
        WaitUntilVisible(MonthYearDisplay);

        var target = monthName.ToLowerInvariant();
        var maxAttempts = 140; // plenty of weeks

        for (var i = 0; i < maxAttempts; i++)
        {
            var currentText = _wait.Until(d =>
            {
                var el = d.FindElement(MonthYearDisplay);
                return el.Displayed ? el.Text.Trim().ToLowerInvariant() : null;
            });

            if (!string.IsNullOrEmpty(currentText) && currentText.Contains(target))
            {
                return this; // target month reached
            }

            var nextButton = _wait.Until(d =>
            {
                try
                {
                    var btn = d.FindElement(NextWeekButton);
                    return (btn.Displayed && btn.Enabled) ? btn : null;
                }
                catch
                {
                    return null;
                }
            });

            if (nextButton == null)
            {
                throw new Exception($"Cannot navigate to month '{monthName}' because the next-week button is unavailable");
            }

            // Scroll and click via JS for reliability
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'smooth',block:'center'});", nextButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", nextButton);

            // small delay before next iteration
            System.Threading.Thread.Sleep(200);
        }

        throw new Exception($"Could not reach month '{monthName}' after {maxAttempts} week steps");
    }

    public AppointmentEditPage NavigateToMonthAndDay(string monthName, string dayNumber)
    {
        // Wait for navigation controls
        WaitUntilVisible(WeekNavigation);
        WaitUntilVisible(MonthYearDisplay);

        var target = monthName.ToLowerInvariant();
        var maxAttempts = 160; // plenty of weeks to traverse months

        for (var i = 0; i < maxAttempts; i++)
        {
            var currentText = _wait.Until(d =>
            {
                var el = d.FindElement(MonthYearDisplay);
                return el.Displayed ? el.Text.Trim().ToLowerInvariant() : null;
            });

            var inTargetMonth = !string.IsNullOrEmpty(currentText) && currentText.Contains(target);
            if (inTargetMonth)
            {
                // Check if the desired day is visible in the current week grid
                var daySpan = _driver.FindElements(By.XPath($"//span[text()='{dayNumber}']"))
                                     .FirstOrDefault(el => el.Displayed);
                if (daySpan != null)
                {
                    return this; // found the day within target month
                }
            }

            // Click next week and continue searching
            var nextButton = _wait.Until(d =>
            {
                try
                {
                    var btn = d.FindElement(By.XPath("//button[contains(normalize-space(.), 'Volgende week')]"));
                    return (btn.Displayed && btn.Enabled) ? btn : null;
                }
                catch
                {
                    return null;
                }
            });

            if (nextButton == null)
            {
                throw new Exception($"Cannot navigate further to find day {dayNumber} in month '{monthName}'");
            }

            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'smooth',block:'center'});", nextButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", nextButton);
            System.Threading.Thread.Sleep(200);
        }

        throw new Exception($"Could not find day {dayNumber} in month '{monthName}' after {maxAttempts} steps");
    }

    public AppointmentEditPage SelectDateAndTime(string dayNumber, string time)
    {
        // Wait for the day slot grid to be visible
        WaitUntilVisible(DaySlotGrid);
        
        // Look for the day that shows the target day number (e.g., "20")
        // The format in DaySlot is: <span>maandag</span><span>20</span>
        // We need to find a span that contains just the day number
        var daySpan = _wait.Until(d =>
        {
            try
            {
                // Find span elements that contain the exact day number
                var spans = d.FindElements(By.XPath($"//span[text()='{dayNumber}']"));
                foreach (var span in spans)
                {
                    if (span.Displayed && span.Text == dayNumber)
                    {
                        return span;
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        });
        
        if (daySpan == null)
        {
            throw new Exception($"Could not find day number {dayNumber} in the calendar");
        }
        
        // Now find the time slot button within the same DaySlot column
        // The structure is: DaySlot > header > time slots
        // We need to go up to the parent DaySlot container and then find the time button
        var daySlotContainer = daySpan.FindElement(By.XPath("ancestor::div[contains(@class, 'flex flex-col')]"));
        
        // Find the time slot button (format: "14:00 - 15:00")
        var timeButton = _wait.Until(d =>
        {
            try
            {
                var buttons = daySlotContainer.FindElements(By.XPath($".//div[contains(text(), '{time}')]"));
                foreach (var btn in buttons)
                {
                    if (btn.Displayed && btn.Text.Contains(time))
                    {
                        return btn;
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        });
        
        if (timeButton == null)
        {
            throw new Exception($"Could not find time slot {time} for day {dayNumber}");
        }
        
        timeButton.Click();
        
        return this;
    }

    public void ConfirmModification()
    {
        // Wait a bit for the UI to transition to confirmation step after selecting time
        System.Threading.Thread.Sleep(1000);
        
        // Try multiple strategies to find the confirm button
        IWebElement button = null;
        
        // Strategy 1: Find by type=submit and text
        try
        {
            button = _driver.FindElement(By.XPath("//button[@type='submit' and contains(., 'Bevestig wijziging')]"));
            if (button != null && button.Displayed && button.Enabled)
            {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'smooth',block:'center'});", button);
                System.Threading.Thread.Sleep(200);
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", button);
                return;
            }
        }
        catch { }
        
        // Strategy 2: Find any button with the text
        try
        {
            button = _driver.FindElement(By.XPath("//button[contains(normalize-space(.), 'Bevestig wijziging')]"));
            if (button != null && button.Displayed && button.Enabled)
            {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'smooth',block:'center'});", button);
                System.Threading.Thread.Sleep(200);
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", button);
                return;
            }
        }
        catch { }
        
        // Strategy 3: Find by green background (the button has bg-green-600)
        try
        {
            button = _driver.FindElement(By.XPath("//button[contains(@class, 'bg-green-600') and contains(., 'Bevestig')]"));
            if (button != null && button.Displayed && button.Enabled)
            {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'smooth',block:'center'});", button);
                System.Threading.Thread.Sleep(200);
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", button);
                return;
            }
        }
        catch { }

        throw new Exception("Could not find or click 'Bevestig wijziging' button with any strategy");
    }
}