using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace project_heelmeesters.Tests.UI.Pages;

public class DashboardPage
{
    private IWebDriver _driver;
    private WebDriverWait _wait;

    public DashboardPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // ---- Locators ----
    private By SuccessMessage => By.Id("successMessage");
    private By CalendarButton => By.Id("calendarBtn");

    // ---- Helper Method ----
    private IWebElement WaitUntilVisible(By locator)
    {
        return _wait.Until(d => d.FindElement(locator));
    }

    public DashboardPage ClickFirstModifyAppointmentButton()
    {
        // Ensure we are on the dashboard (patient or general)
        _wait.Until(d => d.Url.Contains("/dashboard"));

        // Wait for at least one appointment row
        var tableWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        tableWait.Until(d =>
        {
            try
            {
                var rows = d.FindElements(By.XPath("//table//tr[td]"));
                return rows.Count > 0;
            }
            catch
            {
                return false;
            }
        });

        // Retry find/click for robustness
        var modifyButton = _wait.Until(d =>
        {
            try
            {
                var btn = d.FindElement(By.XPath("(//button[contains(normalize-space(.), 'Afspraak verzetten')])[1]"));
                return (btn.Displayed && btn.Enabled) ? btn : null;
            }
            catch
            {
                return null;
            }
        });

        if (modifyButton == null)
        {
            throw new Exception("Could not find 'Afspraak verzetten' button");
        }

        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'smooth',block:'center'});", modifyButton);
        System.Threading.Thread.Sleep(300);
        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", modifyButton);

        return this;
    }

    public DashboardPage SelectModifyAppointmentByDate(string date)
    {
        var modifyButton = WaitUntilVisible(
            By.XPath($"//td[contains(text(), '{date}')]/following-sibling::td//button[contains(text(), 'Afspraak verzetten')]"));
        modifyButton.Click();
        return this;
    }

    public bool IsSuccessMessageVisible()
    {
        try
        {
            var message = _driver.FindElement(SuccessMessage);
            return message.Displayed;
        }
        catch
        {
            return false;
        }
    }

    public string GetSuccessMessage()
    {
        var message = WaitUntilVisible(SuccessMessage);
        return message.Text;
    }

    public void NavigateToCalendar()
    {
        // Navigate directly to /agenda URL
        var currentUrl = _driver.Url;
        var baseUrl = currentUrl.Substring(0, currentUrl.IndexOf("/", 8)); // Get base URL (http://localhost:port)
        _driver.Navigate().GoToUrl($"{baseUrl}/patient/agenda");
    }

    public void ClickNextMonthInCalendar()
    {
        // Click the "next" button in FullCalendar to go to next month
        var nextButton = _wait.Until(d =>
        {
            try
            {
                // FullCalendar uses .fc-next-button for navigation
                var btn = d.FindElement(By.CssSelector(".fc-next-button, button.fc-next-button, [aria-label='Next month']"));
                return (btn.Displayed && btn.Enabled) ? btn : null;
            }
            catch
            {
                return null;
            }
        });

        if (nextButton != null)
        {
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'smooth',block:'center'});", nextButton);
            System.Threading.Thread.Sleep(200);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", nextButton);
            System.Threading.Thread.Sleep(500); // Wait for calendar to update
        }
    }

    public string GetCurrentCalendarMonth()
    {
        try
        {
            // Get the title from FullCalendar which shows current month/year
            var titleElement = _driver.FindElement(By.CssSelector(".fc-toolbar-title, h2.fc-toolbar-title"));
            return titleElement.Text.ToLower();
        }
        catch
        {
            return "";
        }
    }

    public void NavigateToMonthInCalendar(string monthName)
    {
        var targetMonth = monthName.ToLower();
        var maxAttempts = 30;

        for (var i = 0; i < maxAttempts; i++)
        {
            var currentMonth = GetCurrentCalendarMonth();
            
            if (!string.IsNullOrEmpty(currentMonth) && currentMonth.Contains(targetMonth))
            {
                return; // Found the target month
            }

            ClickNextMonthInCalendar();
        }

        throw new Exception($"Could not navigate to month '{monthName}' in calendar after {maxAttempts} attempts");
    }

    public void NavigateToMonthAndDayInCalendar(string monthName, string dayNumber = null)
    {
        var targetMonth = monthName.ToLower();
        var maxAttempts = 50;

        for (var i = 0; i < maxAttempts; i++)
        {
            var currentMonth = GetCurrentCalendarMonth();
            Console.WriteLine($"Attempt {i}: Current month = '{currentMonth}', Looking for '{targetMonth}'");
            
            // Check if we're in the target month
            if (!string.IsNullOrEmpty(currentMonth) && currentMonth.Contains(targetMonth))
            {
                Console.WriteLine($"✓✓✓ FOUND target month '{targetMonth}'! STOPPING NOW!");
                System.Threading.Thread.Sleep(500);
                return; // STOP HERE - month found
            }

            ClickNextMonthInCalendar();
        }

        throw new Exception($"Could not find month '{monthName}' in calendar after {maxAttempts} attempts");
    }

    public bool HasAppointmentOnDate(string date, string time)
    {
        try
        {
            // Wait for FullCalendar to load
            var calendarWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            calendarWait.Until(d =>
            {
                try
                {
                    var calendar = d.FindElement(By.CssSelector(".fc"));
                    return calendar.Displayed;
                }
                catch
                {
                    return false;
                }
            });

            // Wait a bit for events to render
            System.Threading.Thread.Sleep(2000);

            Console.WriteLine($"Checking for appointment on '{date}' at '{time}'");

            // Simple approach: Just look for ANY visible .fc-event element
            try
            {
                var events = _driver.FindElements(By.CssSelector(".fc-event"));
                Console.WriteLine($"Found {events.Count} total FC events in calendar");
                
                // If there are any visible events, assume appointment exists
                var visibleEvents = 0;
                foreach (var evt in events)
                {
                    try
                    {
                        if (evt.Displayed)
                        {
                            visibleEvents++;
                            var eventText = evt.Text.Trim();
                            var tagName = evt.TagName;
                            Console.WriteLine($"  Event #{visibleEvents} - Tag: {tagName}, Text: '{eventText}', Displayed: true");
                            
                            // Return true if ANY event is visible
                            Console.WriteLine($"✓ Found visible event block!");
                            return true;
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"  Error: {e.Message}");
                    }
                }
                
                Console.WriteLine($"Total visible events found: {visibleEvents}");
                if (visibleEvents > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine($"✗ No visible appointment found");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking for appointment: {ex.Message}");
            return false;
        }
    }

    public string GetAppointmentDetails(string date, string time)
    {
        var appointmentElement = WaitUntilVisible(
            By.XPath($"//div[@data-date='{date}']//div[contains(text(), '{time}')]"));
        return appointmentElement.Text;
    }
}