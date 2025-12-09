using OpenQA.Selenium;

namespace Tests.UiTests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;

        public string Url => "http://localhost:55050/login";

        private By Email => By.Id("email");
        private By Password => By.Id("password");
        private By SubmitButton => By.CssSelector("button[type='submit']");
        private By ErrorMessage => By.CssSelector("div.bg-red-100");


        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void GoTo() => _driver.Navigate().GoToUrl(Url);

        public void EnterEmail(string email)
            => _driver.FindElement(Email).SendKeys(email);

        public void EnterPassword(string pw)
            => _driver.FindElement(Password).SendKeys(pw);

        public void Submit()
            => _driver.FindElement(SubmitButton).Click();

        // ErrorMessage uitlezen
        public string GetErrorMessage()
        {
            try
            {
                // als er geen error is, NoSuchElementException voorkomen
                return _driver.FindElement(ErrorMessage).Text.Trim();
            }
            catch (NoSuchElementException)
            {
                return string.Empty;
            }
        }
        public bool IsErrorVisible()
        {
            try
            {
                return _driver.FindElement(ErrorMessage).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
    }
}
