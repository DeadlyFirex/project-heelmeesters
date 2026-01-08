// /UI/Pages/InactivePage.cs
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages
{
    public class InactivePage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public InactivePage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        private By Header => By.CssSelector("h1");

        public void WaitUntilVisible()
        {
            _wait.Until(d =>
            {
                var h1 = d.FindElements(Header)
                          .FirstOrDefault(el => el.Text.Contains("Je account is gedeactiveerd"));
                return h1 != null && h1.Displayed;
            });
        }

        public string GetHeaderText()
        {
            return _driver.FindElement(Header).Text;
        }
    }
}
