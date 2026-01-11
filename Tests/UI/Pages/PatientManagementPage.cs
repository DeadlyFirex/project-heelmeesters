using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages
{
    public class PatientManagementPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public PatientManagementPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public string Url => "http://localhost:55050/admin/anonymize";

        // ---- Locators ----
        private By AnonymizeButtonInRow => By.CssSelector("button.bg-red-500");

        private By TableRows => By.CssSelector("table tbody tr");
        private By FilterId => By.CssSelector("input[placeholder='ID filter']");
        private By FilterName => By.CssSelector("input[placeholder='Naam filter']");
        private By FilterEmail => By.CssSelector("input[placeholder='Email filter']");
        private By NextPageButton => By.XPath("//button[contains(text(),'Volgende')]");
        private By PrevPageButton => By.XPath("//button[contains(text(),'Vorige')]");

        // ---- Navigation ----
        public PatientManagementPage GoTo()
        {
            _driver.Navigate().GoToUrl(Url);
            WaitUntilVisible(TableRows);
            return this;
        }

        // ---- Filters ----
        public PatientManagementPage FilterById(string id)
        {
            var input = _driver.FindElement(FilterId);
            input.Clear();
            input.SendKeys(id);
            return this;
        }

        public PatientManagementPage FilterByName(string name)
        {
            var input = _driver.FindElement(FilterName);
            input.Clear();
            input.SendKeys(name);
            return this;
        }

        public PatientManagementPage FilterByEmail(string email)
        {
            var input = _driver.FindElement(FilterEmail);
            input.Clear();
            input.SendKeys(email);
            return this;
        }

        // ---- Pagination ----
        public PatientManagementPage GoToNextPage()
        {
            var btn = _driver.FindElement(NextPageButton);
            btn.Click();
            return this;
        }

        public PatientManagementPage GoToPreviousPage()
        {
            var btn = _driver.FindElement(PrevPageButton);
            btn.Click();
            return this;
        }

        // ---- Anonimiseren / verwijderen ----
        public PatientManagementPage AnonymizePatient(int id)
        {
            var row = GetRowById(id); // <-- zo vind je de rij met de juiste ID
            var button = row.FindElement(AnonymizeButtonInRow);
            button.Click();

            // Wacht op confirm-alert en accepteer
            var waitAlert = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            waitAlert.Until(driver =>
            {
                try
                {
                    var alert = driver.SwitchTo().Alert();
                    alert.Accept();
                    return true;
                }
                catch (NoAlertPresentException)
                {
                    return false;
                }
            });

            // Wacht tot patiënt verwijderd is uit tabel
            WaitUntilPatientRemoved(id);
            return this;
        }


        // ---- Queries ----
        public bool IsPatientDisplayed(int id)
        {
            return _driver.FindElements(TableRows)
                          .Any(r => r.Text.Contains(id.ToString()));
        }

        public void WaitUntilPatientRemoved(int id, int timeoutSeconds = 15)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
            wait.Until(driver =>
            {
                return !_driver.FindElements(TableRows)
                               .Any(r => r.Text.Contains(id.ToString()));
            });
        }

        // ---- Helpers ----
        private IWebElement GetRowById(int id)
        {
            return _driver.FindElements(TableRows)
                          .FirstOrDefault(r => r.Text.Contains(id.ToString()))
                   ?? throw new InvalidOperationException($"Patient with ID {id} not found");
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
