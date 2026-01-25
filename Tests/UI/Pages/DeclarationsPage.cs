using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Globalization;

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

    private const string DashboardUrl = "http://localhost:55050/administrative/dashboard";
    
    private By DeclarationsNavButton => By.XPath("//nav//*[contains(normalize-space(), 'Declaraties')]");
    private By PageTitle => By.XPath("//h1[contains(., 'Declaraties')]");
    private By Table => By.TagName("table");
    private By TableRows => By.CssSelector("tbody tr");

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

        _wait.Until(d => d.FindElements(By.XPath("//p[contains(., 'worden geladen')]")).Count == 0);
    }
    
    public int ClickSubmitOnFirstAvailable()
    {
        _wait.Until(d => d.FindElements(By.XPath("//p[contains(., 'worden geladen')]")).Count == 0);
        var rows = _wait.Until(d => d.FindElements(By.XPath("//table/tbody/tr")));

        for (int i = 0; i < rows.Count; i++)
        {
            var buttons = rows[i].FindElements(By.XPath(".//button[contains(., 'Versturen')]"));
            if (buttons.Count > 0 && buttons[0].Displayed && buttons[0].Enabled)
            {
                buttons[0].Click();
                return i;
            }
        }
        throw new NoSuchElementException("No available 'Submit' button was found.");
    }
    
    public bool IsTableDisplayed()
    {
        try
        {
            return _wait.Until(d =>
            {
                var elements = d.FindElements(Table);
                return elements.Count > 0 && elements[0].Displayed;
            });
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public List<string>? GetAllStatuses()
    {
        _wait.Until(d => d.FindElements(By.XPath("//p[contains(., 'worden geladen')]")).Count == 0);

        return _wait.Until(d => {
            var statusCells = d.FindElements(By.XPath("//table/tbody/tr/td[9]//span"));
            return statusCells.Count > 0
                ? statusCells.Select(cell => cell.Text.Trim()).ToList()
                : null;
        });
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

    public bool DeclarationExistsForAppointment(
    DateTime appointmentDate,
    string patientName,
    string specialistName,
    string treatment)
    {
        var rows = _driver.FindElements(TableRows);

        foreach (var row in rows)
        {
            var cells = row.FindElements(By.TagName("td")).ToList();
            if (cells.Count < 8) continue;

            var rowPatient = cells[1].Text.Trim();
            var rowAppointmentText = cells[3].Text;
            var rowSpecialist = cells[4].Text.Trim();

            // date is first line in appointment column
            var rowDateText = rowAppointmentText.Split(',')[0].Trim();

            if (!DateTime.TryParseExact(
                    rowDateText,
                    "d-M-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var rowDate))
            {
                continue;
            }

            var treatmentMatches = rowAppointmentText.Contains(treatment, StringComparison.OrdinalIgnoreCase);

            if (rowPatient.Equals(patientName, StringComparison.OrdinalIgnoreCase)
                && rowSpecialist.Contains(specialistName, StringComparison.OrdinalIgnoreCase)
                && rowDate.Date == appointmentDate.Date
                && treatmentMatches)
            {
                return true;
            }
        }

        return false;
    }
}