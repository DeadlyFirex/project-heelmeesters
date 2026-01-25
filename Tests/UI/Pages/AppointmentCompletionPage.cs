using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace project_heelmeesters.Tests.UI.Pages;

public class AppointmentCompletionPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public AppointmentCompletionPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    // ---- Locators ----
    private By PageHeader => By.CssSelector("header[title='Afspraak afronden']");
    private By CompletedBadge => By.XPath("//span[contains(text(),'Afgerond:')]/following-sibling::span");
    private By PatientName => By.XPath("//span[text()='Naam:']/following-sibling::span");
    private By Treatment => By.XPath("//span[text()='Behandeling:']/following-sibling::span");
    private By Date => By.XPath("//span[text()='Datum:']/following-sibling::span");
    private By StartTime => By.XPath("//span[text()='Starttijd:']/following-sibling::span");
    private By EndTime => By.XPath("//span[text()='Eindtijd:']/following-sibling::span");
    private By NotesTextArea => By.Id("result");
    private By CompleteButton => By.XPath("/html/body/div/div/div[2]/div[2]/button");

    // ---- Assertions / Checks ----
    public bool IsLoaded()
    {
        return _wait.Until(d => d.FindElements(PageHeader).Any());
    }

    public string GetCompletionStatus()
    {
        return _driver.FindElement(CompletedBadge).Text.Trim();
    }

    public bool AppointmentDetailsAreVisible()
    {
        return _driver.FindElement(PatientName).Displayed
            && _driver.FindElement(Treatment).Displayed
            && _driver.FindElement(Date).Displayed
            && _driver.FindElement(StartTime).Displayed
            && _driver.FindElement(EndTime).Displayed;
    }

    public bool CompleteButtonIsVisible()
    {
        return _driver.FindElement(CompleteButton).Displayed;
    }

    public bool CompleteButtonIsEnabled()
    {
        return _driver.FindElement(CompleteButton).Enabled;
    }

    // ---- Actions ----
    public AppointmentCompletionPage EnterNotes(string text)
    {
        var notes = _driver.FindElement(NotesTextArea);
        notes.Clear();
        notes.SendKeys(text);
        return this;
    }

    public AppointmentCompletionPage CompleteAppointment()
    {
        _driver.FindElement(CompleteButton).Click();
        return this;
    }
}

