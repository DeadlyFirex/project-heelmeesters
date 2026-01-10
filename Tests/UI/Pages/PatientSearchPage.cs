using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace project_heelmeesters.Tests.UI.Pages;
public class PatientSearchPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public PatientSearchPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/generalpractitioner/patients";

    // ---- Locators ----
    private By BackToDashboardButton => By.XPath("//button[normalize-space()='Back to Dashboard']");
    private By NameOrIdInput => By.CssSelector("input[placeholder='Zoek patiënt op via Naam of Id']");
    private By BirthDateInput => By.CssSelector("input[placeholder='Zoek op geboortedatum (DD-MM-JJJJ)']");
    private By InsurerSelect => By.CssSelector("select[placeholder], select");
    private By PatientsTableRows => By.CssSelector("table tbody tr");
    private By NoResultsMessage => By.XPath("//*[normalize-space()='Geen patiënten gevonden']");

    // ---- Navigation ----
    public PatientSearchPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(NameOrIdInput);
        return this;
    }

    // ---- Search methods ----
    public PatientSearchPage SearchByNameOrId(string query)
    {
        var beforeCount = GetPatientRowsCount();
        var input = WaitUntilVisible(NameOrIdInput);
        input.Clear();
        input.SendKeys(query);

        // dispatch an input event and blur to ensure front-end reacts (debounced updates)
        DispatchInputEvent(input);
        try { input.SendKeys(Keys.Tab); } catch { }

        _wait.Until(driver =>
        {
            return GetPatientRowsCount() != beforeCount || GetNoResultsMessageText() != null;
        });

        return this;
    }

    public PatientSearchPage SearchByBirthDate(string ddMmYyyy)
    {
        var beforeCount = GetPatientRowsCount();
        var input = WaitUntilVisible(BirthDateInput);
        input.Clear();
        input.SendKeys(ddMmYyyy);

        // dispatch input event and blur to trigger update
        DispatchInputEvent(input);
        try { input.SendKeys(Keys.Tab); } catch { }

        _wait.Until(driver =>
        {
            return GetPatientRowsCount() != beforeCount || GetNoResultsMessageText() != null;
        });

        return this;
    }

    public PatientSearchPage ClearSearch()
    {
        var beforeCount = GetPatientRowsCount();

        var nameInput = _driver.FindElement(NameOrIdInput);
        try
        {
            nameInput.Clear();
            // in case Clear() doesn't work, try selecting all and deleting
            nameInput.SendKeys(Keys.Control + "a");
            nameInput.SendKeys(Keys.Delete);
            DispatchInputEvent(nameInput);
        }
        catch
        {
            // 
        }

        var birthInput = _driver.FindElement(BirthDateInput);
        try
        {
            birthInput.Clear();
            birthInput.SendKeys(Keys.Control + "a");
            birthInput.SendKeys(Keys.Delete);
            DispatchInputEvent(birthInput);
        }
        catch
        {
        }

        // Wait until the results update (either rows change or a no-results message appears)
        _wait.Until(driver => GetPatientRowsCount() != beforeCount || GetNoResultsMessageText() != null);

        return this;
    }

    // ---- Result checking helpers ----
    public int GetPatientRowsCount()
    {
        return _driver.FindElements(PatientsTableRows).Count;
    }

    public string? GetNoResultsMessageText()
    {
        var el = _driver.FindElements(NoResultsMessage).FirstOrDefault();
        return el != null && el.Displayed ? el.Text.Trim() : null;
    }

    public List<PatientRow> GetPatients()
    {
        var rows = _driver.FindElements(PatientsTableRows)
                          .Where(r => r.Displayed)
                          .ToList();

        var result = new List<PatientRow>(rows.Count);
        // for each row, parse the cells into list of patients
        foreach (var row in rows)
        {
            try
            {
                var cells = row.FindElements(By.CssSelector("td")).ToList();

                var nameCell = cells.ElementAtOrDefault(0);
                var name = string.Empty;
                var patientNumber = string.Empty;
                if (nameCell != null)
                {
                    var spans = nameCell.FindElements(By.CssSelector("div span")).ToList();
                    name = spans.ElementAtOrDefault(0)?.Text?.Trim() ?? string.Empty;
                    var idRaw = spans.ElementAtOrDefault(1)?.Text?.Trim() ?? string.Empty;
                    patientNumber = idRaw.StartsWith("#") ? idRaw.TrimStart('#') : idRaw;
                }

                var age = cells.ElementAtOrDefault(1)?.Text?.Trim() ?? string.Empty;
                var birthDate = cells.ElementAtOrDefault(2)?.Text?.Trim() ?? string.Empty;
                var gender = cells.ElementAtOrDefault(3)?.Text?.Trim() ?? string.Empty;
                var insurer = cells.ElementAtOrDefault(4)?.Text?.Trim() ?? string.Empty;

                result.Add(new PatientRow(
                    FullName: name,
                    PatientNumber: patientNumber,
                    Age: age,
                    BirthDate: birthDate,
                    Gender: gender,
                    Insurer: insurer,
                    RowElement: row));
            }
            catch (StaleElementReferenceException)
            {
            }
        }

        return result;
    }


    // ---- Private helpers ----
    private void DispatchInputEvent(IWebElement el)
    {
        try
        {
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].dispatchEvent(new Event('input', { bubbles: true }));", el);
        }
        catch
        {
            // ignore
        }
    }

    private IWebElement WaitUntilVisible(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElements(locator).FirstOrDefault();
            return (el != null && el.Displayed) ? el : null;
        });
    }

    // ---- Simple DTO for table rows ----
    public sealed record PatientRow(
        string FullName,
        string PatientNumber,
        string Age,
        string BirthDate,
        string Gender,
        string Insurer,
        IWebElement RowElement);
}
