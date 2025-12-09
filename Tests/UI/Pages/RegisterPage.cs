using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Tests.UiTests.Pages
{
    public class RegisterPage
    {
        private readonly IWebDriver _driver;

        public string Url => "http://localhost:55050/register";

        private By FirstName => By.Id("firstName");
        private By LastName => By.Id("lastName");
        private By Email => By.Id("email");
        private By Password => By.Id("password");
        private By ConfirmPassword => By.Id("confirm_password");

        private By RoleButton(string role) => By.XPath($"//button[text()='{role}']");
        private By Gender => By.XPath("//select[@v-model='form.gender' or @id='gender']");

        private By SubmitButton => By.XPath("//button[contains(text(), 'Registreren')]");

        public RegisterPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void GoTo() => _driver.Navigate().GoToUrl(Url);

        public void SelectRole(string role) =>
            _driver.FindElement(RoleButton(role)).Click();

        public void FillBasics(string first, string last, string email, string pw)
        {
            _driver.FindElement(FirstName).SendKeys(first);
            _driver.FindElement(LastName).SendKeys(last);
            _driver.FindElement(Email).SendKeys(email);
            _driver.FindElement(Password).SendKeys(pw);
            _driver.FindElement(ConfirmPassword).SendKeys(pw);
        }

        public void SelectGender(string gender)
        {
            var select = new SelectElement(_driver.FindElement(Gender));
            select.SelectByText(gender);
        }

        public void Submit() => _driver.FindElement(SubmitButton).Click();
    }
}
