using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages;

public class DeclarationPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public DeclarationPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public string DashboardUrl => "http://localhost:55050/administrative/dashboard";

    // ---- Locators ----
    private By DeclarationsNavButton => By.XPath("//nav//*[contains(normalize-space(), 'Declaraties')]");
    private By PageTitle => By.XPath("//h1[contains(., 'Declaraties')]");
    private By Table => By.TagName("table");

    // ---- Navigatie ----
    public DeclarationPage GoToDashboard()
    {
        _driver.Navigate().GoToUrl(DashboardUrl);
        _wait.Until(d => d.FindElement(DeclarationsNavButton).Displayed);
        return this;
    }

    public void ClickDeclarationsNavigation()
    {
        var btn = _wait.Until(d => d.FindElement(DeclarationsNavButton));
        btn.Click();
        _wait.Until(d => d.FindElement(PageTitle).Displayed);
    }

    // ---- Interacties ----
    public void ClickSubmitOnFirstAvailable()
    {
        var submitButton = By.XPath("//table/tbody/tr//button[contains(., 'Versturen')]");

        var btn = _wait.Until(d => 
        {
            try 
            {
                var el = d.FindElement(submitButton);
                return (el.Displayed && el.Enabled) ? el : null;
            }
            catch (NoSuchElementException) { return null; }
            catch (StaleElementReferenceException) { return null; }
        }) ?? throw new NoSuchElementException("De 'Versturen' knop kon niet worden gevonden of was niet klikbaar.");

        btn.Click();
    }

    // ---- Validaties & Status ----
    public bool IsTableDisplayed()
    {
        try
        {
            return _wait.Until(d => d.FindElement(Table).Displayed);
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public List<string> GetAllStatuses()
    {
        _wait.Until(d => d.FindElements(By.XPath("//table/tbody/tr")).Count > 0);

        var statusCells = _driver.FindElements(By.XPath("//table/tbody/tr/td[9]//span"));
        
        return statusCells.Select(cell => cell.Text.Trim()).ToList();
    }

    public void WaitForStatusToChange(int rowIndex, string expectedStatus)
    {
        var statusXPath = By.XPath($"//table/tbody/tr[{rowIndex + 1}]/td[9]//span");
        
        _wait.Until(d => 
        {
            try 
            {
                var text = d.FindElement(statusXPath).Text.Trim();
                return text.Equals(expectedStatus, StringComparison.OrdinalIgnoreCase);
            }
            catch (StaleElementReferenceException) { return false; }
            catch (NoSuchElementException) { return false; }
        });
    }
}