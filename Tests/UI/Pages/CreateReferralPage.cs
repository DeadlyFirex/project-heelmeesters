using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages
{
    public class CreateReferralPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public CreateReferralPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        // ======================
        // Page URL
        // ======================
        public string Url => "http://localhost:55050/generalpractitioner/referral";

        // ======================
        // Locators
        // ======================
        private By FirstPatientSelect => By.XPath("//label[text()='Kies patiënt']/following-sibling::select");
        private By SpecialismSelect => By.XPath("//label[text()='Kies specialisme']/following-sibling::select");
        private By TreatmentSelect => By.XPath("//label[text()='Kies behandeling']/following-sibling::select");
        private By ReferralReasonInput => By.CssSelector("textarea#referralReason");
        private By SubmitButton => By.CssSelector("button[type='submit']");
        private By SuccessMessage => By.CssSelector("p.text-sm.mt-3.font-medium");

        // ======================
        // Navigation
        // ======================
        public CreateReferralPage GoTo()
        {
            _driver.Navigate().GoToUrl(Url);
            WaitUntilVisible(FirstPatientSelect);
            return this;
        }

        // ======================
        // Interaction Methods
        // ======================
        public CreateReferralPage SelectFirstPatient()
        {
            var selectEl = WaitUntilVisible(FirstPatientSelect);
            var select = new SelectElement(selectEl);

            var firstRealOption = select.Options
                .FirstOrDefault(o => string.IsNullOrWhiteSpace(o.GetAttribute("disabled")) && !string.IsNullOrWhiteSpace(o.Text));

            if (firstRealOption == null)
                throw new InvalidOperationException("No patient options available to select.");

            select.SelectByValue(firstRealOption.GetAttribute("value"));
            return this;
        }

        public CreateReferralPage SelectFirstSpecialism()
        {
            var selectEl = WaitUntilVisible(SpecialismSelect);
            var select = new SelectElement(selectEl);

            var firstRealOption = select.Options
                .FirstOrDefault(o => string.IsNullOrWhiteSpace(o.GetAttribute("disabled")) && !string.IsNullOrWhiteSpace(o.Text));

            if (firstRealOption == null)
                throw new InvalidOperationException("No specialism options available to select.");

            select.SelectByValue(firstRealOption.GetAttribute("value"));
            return this;
        }

        public CreateReferralPage SelectFirstTreatment()
        {
            var selectEl = WaitUntilVisible(TreatmentSelect);
            var select = new SelectElement(selectEl);

            var firstRealOption = select.Options
                .FirstOrDefault(o => string.IsNullOrWhiteSpace(o.GetAttribute("disabled")) && !string.IsNullOrWhiteSpace(o.Text));

            if (firstRealOption == null)
                throw new InvalidOperationException("No treatment options available to select.");

            select.SelectByValue(firstRealOption.GetAttribute("value"));
            return this;
        }

        public CreateReferralPage EnterReferralReason(string reason)
        {
            var textarea = WaitUntilVisible(ReferralReasonInput);
            textarea.Clear();
            textarea.SendKeys(reason);
            return this;
        }

        public CreateReferralPage SubmitReferral()
        {
            var btn = WaitUntilVisible(SubmitButton);
            btn.Click();
            return this;
        }

        // ======================
        // Verification Methods
        // ======================
        public bool IsSubmitEnabled()
        {
            var btn = WaitUntilVisible(SubmitButton);
            return btn.Enabled;
        }

        public string GetSuccessMessageText()
        {
            var msgEl = _wait.Until(d =>
            {
                var el = d.FindElements(SuccessMessage).FirstOrDefault();
                return el != null && el.Displayed ? el : null;
            });

            return msgEl?.Text?.Trim() ?? string.Empty;
        }

        // ======================
        // Private Helpers
        // ======================
        private IWebElement WaitUntilVisible(By locator, int timeoutSeconds = 5)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(d =>
            {
                var el = d.FindElements(locator).FirstOrDefault();
                return (el != null && el.Displayed) ? el : null;
            });
        }
    }
}
