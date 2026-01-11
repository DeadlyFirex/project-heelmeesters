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

        // =========================
        // Locators
        // =========================
        private By TableRows => By.CssSelector("table tbody tr");
        private By FilterId => By.CssSelector("input[placeholder='ID filter']");
        private By FilterName => By.CssSelector("input[placeholder='Naam filter']");
        private By FilterEmail => By.CssSelector("input[placeholder='Email filter']");
        private By NextPageButton => By.XPath("//button[contains(text(),'Volgende')]");
        private By PrevPageButton => By.XPath("//button[contains(text(),'Vorige')]");
        private By AnonymizeButton => By.CssSelector("button.bg-red-500");

        // =========================
        // Navigation
        // =========================
        public PatientManagementPage GoTo()
        {
            _driver.Navigate().GoToUrl(Url);
            WaitUntilTableLoaded();
            return this;
        }

        // =========================
        // Filters
        // =========================
        public PatientManagementPage FilterById(string id)
        {
            var input = _driver.FindElement(FilterId);
            input.Clear();
            input.SendKeys(id);
            WaitForVueUpdate();
            return this;
        }

        public PatientManagementPage FilterByName(string name)
        {
            var input = _driver.FindElement(FilterName);
            input.Clear();
            input.SendKeys(name);
            WaitForVueUpdate();
            return this;
        }

        public PatientManagementPage FilterByEmail(string email)
        {
            var input = _driver.FindElement(FilterEmail);
            input.Clear();
            input.SendKeys(email);
            WaitForVueUpdate();
            return this;
        }

        // =========================
        // Pagination
        // =========================
        public PatientManagementPage GoToNextPage()
        {
            _driver.FindElement(NextPageButton).Click();
            WaitForVueUpdate();
            return this;
        }

        public PatientManagementPage GoToPreviousPage()
        {
            _driver.FindElement(PrevPageButton).Click();
            WaitForVueUpdate();
            return this;
        }

        // =========================
        // Anonymize
        // =========================
        public PatientManagementPage AnonymizePatient(int id)
        {
            EnsurePatientIsVisible(id);

            var row = GetRowById(id);
            row.FindElement(AnonymizeButton).Click();

            AcceptConfirmDialog();
            WaitUntilPatientRemoved(id);

            return this;
        }

        // =========================
        // Assertions / Queries
        // =========================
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
                try
                {
                    return !driver.FindElements(TableRows)
                                  .Any(row => row.Text.Contains(id.ToString()));
                }
                catch (StaleElementReferenceException)
                {
                    return false; // opnieuw proberen
                }
            });
        }


        // =========================
        // Helpers
        // =========================
        private IWebElement GetRowById(int id)
        {
            return _driver.FindElements(TableRows)
                          .FirstOrDefault(r => r.Text.Contains(id.ToString()))
                   ?? throw new InvalidOperationException($"Patient with ID {id} not found");
        }

        private void EnsurePatientIsVisible(int id)
        {
            if (IsPatientDisplayed(id))
                return;

            // probeer volgende pagina
            if (_driver.FindElements(NextPageButton).Any(b => b.Enabled))
            {
                GoToNextPage();
                if (IsPatientDisplayed(id))
                    return;
            }

            throw new InvalidOperationException($"Patient with ID {id} not visible on any page");
        }

        private void AcceptConfirmDialog()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            wait.Until(driver =>
            {
                try
                {
                    driver.SwitchTo().Alert().Accept();
                    return true;
                }
                catch (NoAlertPresentException)
                {
                    return false;
                }
            });
        }

        private void WaitUntilTableLoaded()
        {
            _wait.Until(d =>
                d.FindElements(TableRows).Count > 0 &&
                d.FindElements(TableRows).All(r => r.Displayed)
            );
        }

        private void WaitForVueUpdate()
        {
            System.Threading.Thread.Sleep(300); // Vue debounce/render
        }
    }
}
