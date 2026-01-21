using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace project_heelmeesters.Tests.UI.Pages;

public class AdministrationAppointmentsPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public AdministrationAppointmentsPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public string Url => "http://localhost:8080/administration/appointments";

    // ---- Locators ----
    private By PatientFilter => By.CssSelector("input[placeholder='Naam van de patiënt...']");
    private By SpecialistFilter => By.CssSelector("input[placeholder='Naam van de specialist...']");
    private By AppointmentCards => By.CssSelector("div.bg-white.rounded-xl");
    private By NoAppointmentsMessage => By.CssSelector("p.text-gray-500");
    private By NextPageButton => By.XPath("//button[contains(text(),'Volgende')]");
    private By PrevPageButton => By.XPath("//button[contains(text(),'Vorige')]");

    public AdministrationAppointmentsPage GoToPage(int pageNumber)
    {
        // Simpele implementatie: klik Next/Prev totdat we op juiste pagina zijn
        // Bijvoorbeeld: eerst naar eerste pagina
        while (_driver.FindElements(PrevPageButton).Any(b => b.Enabled))
        {
            PrevPage();
            Thread.Sleep(300);
        }

        for (int i = 1; i < pageNumber; i++)
        {
            var next = _driver.FindElements(NextPageButton).FirstOrDefault();
            if (next != null && next.Enabled)
                next.Click();
            Thread.Sleep(300);
        }

        return this;
    }

    // ---- Navigation ----
    public AdministrationAppointmentsPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(PatientFilter);
        return this;
    }

    // ---- Filters ----
    public AdministrationAppointmentsPage FilterByPatient(string name)
    {
        var el = WaitUntilVisible(PatientFilter);
        el.Clear();
        el.SendKeys(name);
        return this;
    }


    public AdministrationAppointmentsPage FilterBySpecialist(string name)
    {
        var el = WaitUntilVisible(SpecialistFilter);
        el.Clear();
        el.SendKeys(name);
        return this;
    }

    // ---- Appointments ----
    public int GetAppointmentCount()
    {
        return _driver.FindElements(AppointmentCards).Count;
    }

    public bool IsNoAppointmentsVisible()
    {
        var el = _driver.FindElements(NoAppointmentsMessage).FirstOrDefault();
        return el != null && el.Displayed;
    }

    public AdministrationAppointmentsPage ClickEditForAppointment(int index = 0)
    {
        var cards = _driver.FindElements(AppointmentCards);
        if (cards.Count <= index)
            throw new InvalidOperationException("Not enough appointments available.");

        var editButton = cards[index].FindElement(By.XPath(".//button[contains(text(),'Wijzig')]"));
        editButton.Click();
        return this;
    }

    public AdministrationAppointmentsPage ClickCancelForAppointment(int index = 0)
    {
        // Herhaal ophalen van cards vlak voor click
        var cards = _driver.FindElements(AppointmentCards);
        if (cards.Count <= index)
            throw new InvalidOperationException("Not enough appointments available.");

        var cancelButton = cards[index].FindElement(By.XPath(".//button[contains(text(),'Annuleer')]"));
        cancelButton.Click();

        // DOM verandert, dus niet vasthouden aan oude referenties
        return this;
    }

    // ---- Pagination ----
    public AdministrationAppointmentsPage NextPage()
    {
        var btn = WaitUntilClickable(NextPageButton);
        btn.Click();
        return this;
    }

    public AdministrationAppointmentsPage PrevPage()
    {
        var btn = WaitUntilClickable(PrevPageButton);
        btn.Click();
        return this;
    }
    // Haal appointment id op basis van index op huidige pagina
    public int GetAppointmentIdAtIndex(int index)
    {
        var cards = _driver.FindElements(AppointmentCards);
        if (index >= cards.Count) return -1;
        return int.Parse(cards[index].GetAttribute("data-id"));
    }

    // Check of een specifieke afspraak zichtbaar is, door alle pagina’s te doorlopen
    public bool IsAppointmentVisible(int appointmentId)
    {
        // Start op eerste pagina
        GoToPage(1);

        do
        {
            if (_driver.FindElements(AppointmentCards)
                       .Any(a => a.GetAttribute("data-id") == appointmentId.ToString()))
            {
                return true;
            }

            var nextButton = _driver.FindElements(NextPageButton).FirstOrDefault();
            if (nextButton == null || !nextButton.Enabled)
                break;

            nextButton.Click();
            Thread.Sleep(500); // korte wait voor DOM update
        } while (true);

        // Niet gevonden
        return false;
    }


    // ---- Helpers ----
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
