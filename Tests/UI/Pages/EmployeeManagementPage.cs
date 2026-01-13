using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages
{
    public class EmployeeManagementPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public EmployeeManagementPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15)); // langer voor Vue updates
        }

        public string Url => "http://localhost:55050/admin/employeemanage";

        private By TableRows => By.CssSelector("table tbody tr");

        // ---- Navigation ----
        public EmployeeManagementPage GoTo()
        {
            _driver.Navigate().GoToUrl(Url);
            WaitUntilVisible(TableRows);
            return this;
        }

        private IWebElement GetRowByUserId(int userId)
        {
            return _driver.FindElements(TableRows)
                          .FirstOrDefault(r => r.Text.Contains(userId.ToString()))
                   ?? throw new InvalidOperationException($"User with ID {userId} not found");
        }

        // ---- Actions ----
        public void ToggleEmployee(int userId)
        {
            var row = GetRowByUserId(userId);
            var button = row.FindElement(By.CssSelector("button"));
            button.Click();
        }

        // ---- Queries ----
        public bool IsEmployeeActive(int userId)
        {
            var row = GetRowByUserId(userId);
            var text = row.FindElement(By.CssSelector("button")).Text.Trim().ToLower();
            return text.Contains("deactiveren"); // knop toont 'Deactiveren' → medewerker actief
        }

        // ---- Wait helpers ----
        public void WaitUntilEmployeeStatus(int userId, bool shouldBeActive)
        {
            _wait.Until(driver =>
            {
                try
                {
                    var row = GetRowByUserId(userId);
                    var text = row.FindElement(By.CssSelector("button")).Text.Trim().ToLower();

                    if (shouldBeActive && text.Contains("deactiveren")) return true;
                    if (!shouldBeActive && text.Contains("activeren")) return true;

                    return false;
                }
                catch
                {
                    return false; // DOM nog niet geüpdatet
                }
            });
        }

        private void WaitUntilVisible(By locator)
        {
            _wait.Until(driver =>
            {
                var elements = driver.FindElements(locator);
                return elements.Count > 0 && elements.All(e => e.Displayed);
            });
        }
    }
}
