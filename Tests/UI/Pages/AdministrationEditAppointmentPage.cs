using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

public class AdministrationEditAppointmentPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public AdministrationEditAppointmentPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // ---- Locators ----
    private By Header => By.XPath("//h2[contains(text(),'Afspraak wijzigen')]");
    private By CurrentTime => By.XPath("//p[strong[contains(text(),'Huidige tijd:')]]");
    private By DaySlots => By.CssSelector("button"); // alle tijdslot buttons
    private By ConfirmButton => By.XPath("//button[contains(text(),'Bevestig Update')]");
    private By Step2Header => By.XPath("//h3[contains(text(),'Bevestig Update')]");

    // ---- Waits ----
    public AdministrationEditAppointmentPage WaitUntilLoaded()
    {
        _wait.Until(driver => driver.FindElement(Header).Displayed);
        // Extra: wacht tot er minimaal 1 slot zichtbaar is
        _wait.Until(driver => driver.FindElements(DaySlots).Any(b => b.Displayed && b.Enabled));
        return this;
    }

    public string GetCurrentTimeText()
    {
        return _wait.Until(driver => driver.FindElement(CurrentTime).Text);
    }

    public AdministrationEditAppointmentPage SelectFirstAvailableSlot()
    {
        var slots = _driver.FindElements(DaySlots)
            .Where(b => b.Displayed && b.Enabled)
            .ToList();

        if (!slots.Any())
            throw new InvalidOperationException("No available slots found.");

        // Klik het eerste beschikbare slot
        slots.First().Click();

        // Wacht tot de confirm-step zichtbaar wordt (Vue update)
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(d =>
        {
            var el = d.FindElements(Step2Header).FirstOrDefault();
            return el != null && el.Displayed;
        });

        return this;
    }


    public AdministrationEditAppointmentPage ConfirmUpdate()
    {
        var btn = _wait.Until(driver =>
        {
            var b = driver.FindElement(ConfirmButton);
            return (b.Displayed && b.Enabled) ? b : null;
        });
        btn.Click();
        return this;
    }

    public bool IsConfirmStepVisible(int timeoutSeconds = 10)
    {
        try
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(d =>
            {
                var el = d.FindElements(Step2Header).FirstOrDefault();
                return el != null && el.Displayed;
            });
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

}
