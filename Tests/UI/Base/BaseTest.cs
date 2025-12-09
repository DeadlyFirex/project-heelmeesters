using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace Tests.UiTests.Base
{
    public class BaseTest : IDisposable
    {
        protected IWebDriver Driver { get; private set; }

        public BaseTest()
        {
            new DriverManager().SetUpDriver(new ChromeConfig());
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            Driver = new ChromeDriver(options);
        }

        public void Dispose()
        {
            Driver.Quit();
        }
    }
}
