using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace project_heelmeesters.Tests.UI.Pages
{
    public class AdminUploadPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public AdminUploadPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        public string Url => "http://localhost:55050/admin/massimport";

        // ---- Locators ----
        private By FileInput => By.Id("fileUpload");
        private By UploadButton => By.XPath("//button[contains(text(), 'Uploaden')]");
        private By SuccessMessage => By.CssSelector("p.text-green-500");
        private By ErrorMessage => By.CssSelector("p.text-red-500");

        // ---- Navigation ----
        public AdminUploadPage GoTo()
        {
            _driver.Navigate().GoToUrl(Url);

            // Wacht tot file input bestaat in de DOM
            _wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(FileInput);
                    return el != null; // Displayed check weghalen
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
            });

            return this;
        }


        // ---- Interactions ----
        public AdminUploadPage ClickUpload()
        {
            _driver.FindElement(UploadButton).Click();
            return this;
        }

        // ---- Helpers ----
        public bool IsUploadSuccessVisible()
        {
            return WaitUntilVisible(SuccessMessage) != null;
        }

        public string GetErrorMessage()
        {
            var el = WaitUntilVisible(ErrorMessage);
            return el?.Text ?? string.Empty;
        }

        private IWebElement WaitUntilVisible(By locator)
        {
            try
            {
                return _wait.Until(d =>
                {
                    try
                    {
                        var el = d.FindElement(locator);
                        return el.Displayed ? el : null;
                    }
                    catch (NoSuchElementException)
                    {
                        return null;
                    }
                });
            }
            catch
            {
                return null;
            }
        }
    }
}
