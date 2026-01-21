using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages
{
    public class CreateMedicalRecordPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public CreateMedicalRecordPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        public string Url => "http://localhost:55050/medicalrecord/create";

        // ---- Locators ----
        private By HeaderTitle => By.CssSelector("h2.text-2xl");
        private By PatientSelect => By.XPath("//label[contains(normalize-space(.), 'Patient')]/following::select[1]");
        private By DescriptionTextarea => By.XPath("//label[contains(normalize-space(.), 'Beschrijving')]/following::textarea[1]");
        private By DiagnosesTextarea => By.XPath("//label[contains(normalize-space(.), 'Diagnose')]/following::textarea[1]");
        private By MedicalReportsTextarea => By.XPath("//label[contains(normalize-space(.), 'Medische resultaten')]/following::textarea[1]");
        private By SubmitButton => By.CssSelector("form button[type='submit']");
        private By SuccessMessage => By.CssSelector("div.text-green-600.font-medium.text-center");
        private By ErrorMessage => By.CssSelector("form div.text-red-600");

        // ---- Navigation ----
        public CreateMedicalRecordPage GoTo()
        {
            _driver.Navigate().GoToUrl(Url);
            WaitUntilVisible(HeaderTitle);
            return this;
        }
        public void GoToUnauthorized()
        {
            _driver.Navigate().GoToUrl(Url);
            // Wacht maximaal 5 sec tot Forbidden zichtbaar is
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.Id("403"));
                    return el.Displayed;
                }
                catch
                {
                    return false;
                }
            });
        }
        // ---- Interactions ----
        public CreateMedicalRecordPage SelectPatientByIndex(int index)
        {
            var selectEl = WaitUntilVisible(PatientSelect);
            var select = new SelectElement(selectEl);
            var options = select.Options.Where(o => !string.IsNullOrEmpty(o.GetAttribute("value")) && o.Enabled).ToList();
            if (!options.Any()) throw new InvalidOperationException("No selectable patients available.");
            select.SelectByValue(options[index].GetAttribute("value"));
            DispatchChangeEvent(PatientSelect);
            return this;
        }

        public CreateMedicalRecordPage EnterDescription(string text)
        {
            var ta = WaitUntilVisible(DescriptionTextarea);
            ta.Clear();
            ta.SendKeys(text);
            return this;
        }

        public CreateMedicalRecordPage EnterDiagnoses(string text)
        {
            var ta = WaitUntilVisible(DiagnosesTextarea);
            ta.Clear();
            ta.SendKeys(text);
            return this;
        }

        public CreateMedicalRecordPage EnterMedicalReports(string text)
        {
            var ta = WaitUntilVisible(MedicalReportsTextarea);
            ta.Clear();
            ta.SendKeys(text);
            return this;
        }

        public CreateMedicalRecordPage SubmitForm()
        {
            var btn = WaitUntilClickable(SubmitButton);
            btn.Click();

            // Probeer een success message te vinden, maar timeout als deze niet verschijnt
            try
            {
                _wait.Until(driver =>
                {
                    var el = driver.FindElements(SuccessMessage).FirstOrDefault();
                    return el != null && el.Displayed;
                });
            }
            catch (WebDriverTimeoutException)
            {
                // Geen success message is OK bij geval van HTML5 required fields
            }

            return this;
        }

        public CreateMedicalRecordPage SelectFirstPatient()
        {
            return SelectPatientByIndex(0);
        }

        // ---- Checks ----
        public bool IsAtCreatePage()
        {
            var el = _driver.FindElements(HeaderTitle).FirstOrDefault();
            return el != null && el.Displayed && el.Text.Trim().Contains("Vul Medisch Dossier Aan", StringComparison.OrdinalIgnoreCase);
        }

        public bool IsSubmitEnabled()
        {
            var el = _driver.FindElements(SubmitButton).FirstOrDefault();
            return el != null && el.Displayed && el.Enabled;
        }

        public string? GetSuccessMessageText()
        {
            var el = _driver.FindElements(SuccessMessage).FirstOrDefault();
            return el != null && el.Displayed ? el.Text.Trim() : null;
        }

        public string? GetErrorMessageText()
        {
            var el = _driver.FindElements(ErrorMessage).FirstOrDefault();
            return el != null && el.Displayed ? el.Text.Trim() : null;
        }

        public List<string> GetPatientOptions()
        {
            var el = WaitUntilVisible(PatientSelect);
            return el.FindElements(By.TagName("option")).Select(o => o.Text.Trim()).ToList();
        }

        // ---- Private helpers ----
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

        private void DispatchChangeEvent(By locator)
        {
            try
            {
                var el = _driver.FindElements(locator).FirstOrDefault();
                if (el == null) return;
                var js = "var e = new Event('change', { bubbles: true }); arguments[0].dispatchEvent(e);";
                ((IJavaScriptExecutor)_driver).ExecuteScript(js, el);
            }
            catch (Exception ex) {
                Console.WriteLine($"DispatchChangeEvent failed for {locator}: {ex.Message}");
            }
        }
    }
}
