using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Tests.UiTests.Pages
{
    public class RegisterPage
    {
        private readonly IWebDriver _driver;

        public string Url => "http://localhost:55050/register";

        // Basisvelden
        private By FirstName => By.Id("firstName");
        private By LastName => By.Id("lastName");
        private By Email => By.Id("email");
        private By Password => By.Id("password");
        private By ConfirmPassword => By.Id("confirm_password");

        // Role selector
        private By RoleButton(string role) => By.XPath($"//button[text()='{role}']");

        // Gender select
        // Gender select
        private By Gender => By.XPath("//label[contains(text(),'Geslacht')]/following-sibling::select");

        // Patiënt-specifiek
        private By DateOfBirth => By.Id("dob");
        private By DoctorSelect => By.XPath("//label[contains(text(),'Kies huisarts')]/following-sibling::select");

        // Medewerker-specifiek
        private By BigNumber => By.Id("big");

        // Submit button
        private By SubmitButton => By.CssSelector("button[type='submit']");

        // Error message
        private By ErrorMessage => By.CssSelector("div.bg-red-100");

        public RegisterPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Navigatie
        public void GoTo() => _driver.Navigate().GoToUrl(Url);

        // Basis invullen
        public void FillBasics(string first, string last, string email, string pw)
        {
            _driver.FindElement(FirstName).Clear();
            _driver.FindElement(FirstName).SendKeys(first);

            _driver.FindElement(LastName).Clear();
            _driver.FindElement(LastName).SendKeys(last);

            _driver.FindElement(Email).Clear();
            _driver.FindElement(Email).SendKeys(email);

            _driver.FindElement(Password).Clear();
            _driver.FindElement(Password).SendKeys(pw);

            _driver.FindElement(ConfirmPassword).Clear();
            _driver.FindElement(ConfirmPassword).SendKeys(pw);
        }

        // Role selecteren
        public void SelectRole(string role)
        {
            _driver.FindElement(RoleButton(role)).Click();
        }

        // Gender selecteren
        public void SelectGender(string gender)
        {
            var select = new SelectElement(_driver.FindElement(Gender));
            select.SelectByText(gender);
        }

        // Patiënt-specifiek invullen
        public void FillPatientFields(string dob, string doctorId)
        {
            _driver.FindElement(DateOfBirth).SendKeys(dob);
            var select = new SelectElement(_driver.FindElement(DoctorSelect));
            select.SelectByValue(doctorId);
        }

        // Medewerker-specifiek invullen
        public void FillBigNumber(string big)
        {
            _driver.FindElement(BigNumber).SendKeys(big);
        }

        // Submit
        public void Submit() => _driver.FindElement(SubmitButton).Click();

        // Error message uitlezen
        public string GetErrorMessage()
        {
            try
            {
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
