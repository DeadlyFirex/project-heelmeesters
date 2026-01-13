using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace project_heelmeesters.Tests.UI.Pages;

public class RoleManagmentPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public RoleManagmentPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:55050/admin/manageroles";

    // ---- Locators ----
    private By Table => By.CssSelector("table");
    private By TableRows => By.CssSelector("tbody tr");

    private By SortByIdHeader => By.XPath("//th[contains(text(),'ID')]");
    private By SortByEmailHeader => By.XPath("//th[contains(text(),'Email')]");

    // ---- Navigation ----
    public RoleManagmentPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(Table);
        return this;
    }

    // ---- Helpers ----
    private IWebElement GetRowByUserId(int userId)
    {
        return _driver.FindElements(TableRows)
            .First(row => row.Text.Contains(userId.ToString()));
    }

    // ---- Sorting ----
    public RoleManagmentPage SortById()
    {
        WaitUntilClickable(SortByIdHeader).Click();
        return this;
    }

    public RoleManagmentPage SortByEmail()
    {
        WaitUntilClickable(SortByEmailHeader).Click();
        return this;
    }

    // ---- Role Actions ----
    public RoleManagmentPage AddRoleToUser(int userId, string roleName)
    {
        var row = GetRowByUserId(userId);

        var select = row.FindElement(By.TagName("select"));
        new SelectElement(select).SelectByText(roleName);

        var addButton = row.FindElement(By.XPath(".//button[contains(text(),'Toevoegen')]"));
        addButton.Click();

        return this;
    }
    public RoleManagmentPage RemoveRoleFromUser(int userId, string roleName)
    {
        // Klik op de remove knop
        var row = GetRowByUserId(userId);
        var roleBadge = row.FindElements(By.CssSelector("span"))
                           .FirstOrDefault(span => span.Text.Contains(roleName));

        if (roleBadge != null)
        {
            var removeButton = roleBadge.FindElement(By.TagName("button"));
            removeButton.Click();
        }

        // Wacht tot de rol echt verdwenen is
        _wait.Until(driver =>
        {
            try
            {
                var updatedRow = GetRowByUserId(userId);
                // Check of de badge nog bestaat
                return updatedRow.FindElements(By.CssSelector("span"))
                                 .All(span => !span.Text.Contains(roleName));
            }
            catch (StaleElementReferenceException)
            {
                return true; // DOM geüpdatet, rol weg
            }
            catch (InvalidOperationException)
            {
                return true; // row niet gevonden → rol weg
            }
        });

        return this;
    }


    public bool UserHasRole(int userId, string roleName)
    {
        try
        {
            var row = GetRowByUserId(userId); // DOM opnieuw ophalen
            return row.FindElements(By.CssSelector("span"))
                      .Any(span => span.Text.Contains(roleName));
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }



    public int GetUserCount()
    {
        return _driver.FindElements(TableRows).Count;
    }

    // ---- Wait helpers ----
    private IWebElement WaitUntilVisible(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElement(locator);
            return el.Displayed ? el : null;
        });
    }

    private IWebElement WaitUntilClickable(By locator)
    {
        return _wait.Until(driver =>
        {
            var el = driver.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null;
        });
    }
}
