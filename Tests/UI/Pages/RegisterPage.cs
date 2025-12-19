using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages;

public class RegisterPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public RegisterPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/register";

    // ---- Locators ----
    private By FirstName => By.Id("firstName");
    private By LastName => By.Id("lastName");
    private By Email => By.Id("email");
    private By Password => By.Id("password");
    private By ConfirmPassword => By.Id("confirm_password");

    private By Gender => By.XPath("//label[contains(text(),'Geslacht')]/following-sibling::select");
    private By DateOfBirth => By.Id("dob");
    private By DoctorSelect => By.XPath("//label[contains(text(),'Kies huisarts')]/following-sibling::select");
    private By InsurerSelect => By.XPath("//label[contains(text(),'Kies verzekeraar')]/following-sibling::select");
    private By BigNumber => By.Id("big");

    private By SubmitButton => By.CssSelector("button[type='submit']");
    private By ErrorMessage => By.CssSelector("div.bg-red-100");

    private By FieldError(string fieldId) =>
        By.CssSelector($"[data-testid='{fieldId}-error']");

    private By SelectError(string labelText) =>
     By.XPath($"//label[contains(text(),'{labelText}')]/following-sibling::p[contains(@class,'text-red-600')]");


    private By RoleButton(string role) => By.XPath($"//button[text()='{role}']");

    // ---- Navigation ----
    public RegisterPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(FirstName);
        return this;
    }

    // ---- Basic Fields ----
    public RegisterPage FillBasics(string first, string last, string email, string pw)
    {
        EnterText(FirstName, first);
        EnterText(LastName, last);
        EnterText(Email, email);
        EnterText(Password, pw);
        EnterText(ConfirmPassword, pw);
        return this;
    }

    public RegisterPage SelectRole(string role)
    {
        WaitUntilClickable(RoleButton(role)).Click();
        return this;
    }

    public RegisterPage SelectGender(string gender)
    {
        var element = WaitUntilVisible(Gender);
        var select = new SelectElement(element);
        select.SelectByText(gender);
        return this;
    }

    // ---- Patient-specific ----
    public RegisterPage FillPatientFields(string dob, string doctorId, string insurerId)
    {
        EnterText(DateOfBirth, dob);

        var doctorSelect = new SelectElement(WaitUntilVisible(DoctorSelect));
        doctorSelect.SelectByValue(doctorId);

        var insurerSelect = new SelectElement(WaitUntilVisible(InsurerSelect));
        insurerSelect.SelectByValue(insurerId);

        return this;
    }

    // ---- Employee-specific ----
    public RegisterPage FillBigNumber(string big)
    {
        EnterText(BigNumber, big);
        return this;
    }

    // ---- Submit ----
    public RegisterPage Submit()
    {
        WaitUntilClickable(SubmitButton).Click();
        return this;
    }

    // ---- Error handling ----
    public string GetErrorMessage()
    {
        var el = _driver.FindElements(ErrorMessage).FirstOrDefault();
        return el?.Text.Trim() ?? string.Empty;
    }

    public bool IsErrorVisible()
    {
        var el = _driver.FindElements(ErrorMessage).FirstOrDefault();
        return el != null && el.Displayed;
    }

    public string GetFieldError(string fieldId)
    {
        var el = _driver.FindElements(FieldError(fieldId)).FirstOrDefault();
        return el?.Text.Trim() ?? string.Empty;
    }

    public bool HasFieldError(string fieldId)
    {
        return _driver.FindElements(FieldError(fieldId)).Any(e => e.Displayed);
    }

    public string GetSelectError(string labelText)
    {
        return _driver.FindElements(SelectError(labelText))
                      .FirstOrDefault()?.Text.Trim() ?? string.Empty;
    }

    public bool WaitForFieldError(string fieldId)
    {
        return _wait.Until(d =>
            d.FindElements(FieldError(fieldId)).Any(e => e.Displayed)
        );
    }


    // ---- Private helpers ----
    private void EnterText(By locator, string text)
    {
        var el = WaitUntilVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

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
}
