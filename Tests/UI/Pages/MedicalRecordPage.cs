using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages
{
    public class MedicalRecordPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public MedicalRecordPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        public string Url => "http://localhost:55050/medicalrecord";

        // ---- Locators ----
        private By HeaderTitle => By.XPath("//h2[contains(text(),'Medisch dossier van')]");
        private By AccessDeniedMessage => By.XPath("//div[contains(text(),'geen toegang')]");
        private By NoRecordsMessage => By.XPath("//div[contains(text(),'Geen medisch dossier gevonden')]");
        private By MedicalRecordCards => By.CssSelector("div.bg-white.rounded-xl.shadow-md");
        private By RecordDetailsPanel => By.CssSelector("div.bg-white.border-t.border-gray-200");
        private By RecordHeader => By.CssSelector("div.cursor-pointer");

        // ---- Navigation ----
        public MedicalRecordPage GoTo()
        {
            _driver.Navigate().GoToUrl(Url);
            return this;
        }

        public MedicalRecordPage GoToUrlWithQuery(string query)
        {
            _driver.Navigate().GoToUrl(Url + query);
            return this;
        }

        // ---- Interactions ----
        public void ToggleFirstMedicalRecord()
        {
            var header = _wait.Until(driver =>
            {
                var el = driver.FindElements(RecordHeader).FirstOrDefault();
                return el != null && el.Displayed ? el : null;
            });

            header.Click();
        }

        // ---- Checks ----
        public bool IsMedicalRecordVisible()
        {
            try
            {
                _wait.Until(driver => driver.FindElements(HeaderTitle).Any() && driver.FindElements(MedicalRecordCards).Any());
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsAccessDeniedShown()
        {
            try
            {
                _wait.Until(driver => driver.FindElements(AccessDeniedMessage).Any(el => el.Displayed));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsNoMedicalRecordMessageShown()
        {
            return _driver.FindElements(NoRecordsMessage).Any();
        }

        public bool IsMedicalRecordCollapsed()
        {
            var el = _driver.FindElements(RecordDetailsPanel).FirstOrDefault();
            if (el == null) return false;

            var style = el.GetAttribute("style");
            return style != null && style.Contains("display: none");
        }

        public bool IsMedicalRecordExpanded()
        {
            var el = _driver.FindElements(RecordDetailsPanel).FirstOrDefault();
            if (el == null) return false;

            var style = el.GetAttribute("style");
            return string.IsNullOrEmpty(style) || !style.Contains("display: none");
        }
    }
}