using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace project_heelmeesters.Tests.UI.Pages;

public class CreateReferralPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public CreateReferralPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }
    public string Url => "http://localhost:55050/generalpractitioner/referral";

    // ---- Locators ----
    private By HeaderTitle => By.CssSelector("header h1");
    private By LogoutButton => By.XPath("//header//button[normalize-space()='Log uit']");
    private By BackToDashboardButton => By.XPath("//button[normalize-space()='← Dashboard' or normalize-space()='← Dashboard']");

    // form selects - use label-based XPath to avoid nth-of-type fragility
    private By PatientSelect => By.XPath("//label[contains(normalize-space(.), 'Kies patiënt')]/following::select[1]");
    private By SpecialismSelect => By.XPath("//label[contains(normalize-space(.), 'Kies specialisme')]/following::select[1]");
    private By TreatmentSelect => By.XPath("//label[contains(normalize-space(.), 'Kies behandeling')]/following::select[1]");

    private By ReferralReason => By.Id("referralReason");
    private By SubmitButton => By.CssSelector("form button[type='submit']");
    private By MainForm => By.CssSelector("form");
    private By SuccessMessage => By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'), 'verwijzing') or contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'), 'opgeslagen') or @role='alert']");

    // ---- Navigation ----
    public CreateReferralPage GoTo()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(HeaderTitle);
        return this;
    }

    // ---- Interactions ----

    public CreateReferralPage SelectFirstPatient()
    {
        SelectOptionByIndexSkippingPlaceholders(PatientSelect, 0);
        // dispatch change so frontend reacts quickly
        DispatchChangeEvent(PatientSelect);
        return this;
    }

    public CreateReferralPage SelectFirstSpecialism()
    {
        // Wait until specialism select is present and populated (skip placeholder options).
        _wait.Until(driver =>
        {
            try
            {
                var el = driver.FindElements(SpecialismSelect).FirstOrDefault();
                if (el == null || !el.Displayed) return false;

                var opts = el.FindElements(By.TagName("option"))
                             .Where(o =>
                             {
                                 var val = o.GetAttribute("value");
                                 return !string.IsNullOrEmpty(val) && o.Enabled;
                             })
                             .ToList();

                return opts.Any();
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        });

        // Select the first non-placeholder option (scroll/click first to ensure focus)
        SelectOptionByIndexSkippingPlaceholders(SpecialismSelect, 0);
        DispatchChangeEvent(SpecialismSelect);

        // After selecting specialism, treatments are usually populated. Wait for treatments to appear (if applicable).
        _wait.Until(driver =>
        {
            try
            {
                var el = driver.FindElements(TreatmentSelect).FirstOrDefault();
                if (el == null) return true; // if treatment select isn't present in some builds, proceed
                return el.Enabled && el.FindElements(By.TagName("option")).Any(o => !string.IsNullOrEmpty(o.GetAttribute("value")));
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        });

        return this;
    }

    public CreateReferralPage SelectFirstTreatment()
    {
        // wait until treatment select is enabled and has selectable options
        _wait.Until(driver =>
        {
            try
            {
                var el = driver.FindElements(TreatmentSelect).FirstOrDefault();
                return el != null && el.Enabled && el.FindElements(By.TagName("option")).Any(o => !string.IsNullOrEmpty(o.GetAttribute("value")));
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        });

        SelectOptionByIndexSkippingPlaceholders(TreatmentSelect, 0);
        DispatchChangeEvent(TreatmentSelect);
        return this;
    }

    public CreateReferralPage EnterReferralReason(string reason)
    {
        var ta = WaitUntilVisible(ReferralReason);
        ta.Clear();
        ta.SendKeys(reason);
        return this;
    }

    public CreateReferralPage SubmitReferral()
    {
        var btn = WaitUntilClickable(SubmitButton);
        btn.Click();

        // wait for a success message
        _wait.Until(driver =>
        {
            var success = driver.FindElements(SuccessMessage).FirstOrDefault();
            return success != null && success.Displayed;
        });

        return this;
    }

    // ---- Checks & helpers ----

    public bool IsAtReferralPage()
    {
        var el = _driver.FindElements(HeaderTitle).FirstOrDefault();
        return el != null && el.Displayed && el.Text?.Trim().Contains("Nieuwe verwijzing", StringComparison.OrdinalIgnoreCase) == true;
    }

    public bool IsSubmitEnabled()
    {
        var el = _driver.FindElements(SubmitButton).FirstOrDefault();
        return el != null && el.Displayed && el.Enabled;
    }

    public List<string> GetPatientOptions()
    {
        return GetSelectOptionsText(PatientSelect);
    }

    public List<string> GetSpecialismOptions()
    {
        return GetSelectOptionsText(SpecialismSelect);
    }

    public List<string> GetTreatmentOptions()
    {
        return GetSelectOptionsText(TreatmentSelect);
    }

    public string? GetSuccessMessageText()
    {
        var el = _driver.FindElements(SuccessMessage).FirstOrDefault();
        return el != null && el.Displayed ? el.Text.Trim() : null;
    }

    // ---- Private helpers ----

    private void SelectOptionByIndexSkippingPlaceholders(By selectLocator, int indexOfNonPlaceholder)
    {
        var selEl = WaitUntilVisible(selectLocator);

        // clicking the select helps frameworks populate options or open dropdowns
        try
        {
            selEl.Click();
        }
        catch
        {
            // ignore
        }

        var select = new SelectElement(selEl);

        var validOptions = select.Options
                                 .Where(o => o.Enabled && !string.IsNullOrEmpty(o.GetAttribute("value")))
                                 .ToList();

        if (!validOptions.Any())
        {
            throw new InvalidOperationException("No selectable options available for " + selectLocator);
        }

        var option = validOptions.ElementAtOrDefault(indexOfNonPlaceholder);
        if (option == null)
        {
            throw new ArgumentOutOfRangeException(nameof(indexOfNonPlaceholder), "Requested option index out of range.");
        }

        select.SelectByValue(option.GetAttribute("value"));

        // Dispatch a change/input event so front-end frameworks respond
        DispatchChangeEvent(selectLocator);
    }

    private void DispatchChangeEvent(By elementLocator)
    {
        try
        {
            var el = _driver.FindElements(elementLocator).FirstOrDefault();
            if (el == null) return;
            var js = "var e = new Event('change', { bubbles: true }); arguments[0].dispatchEvent(e);";
            ((IJavaScriptExecutor)_driver).ExecuteScript(js, el);
        }
        catch
        {
            // ignore
        }
    }

    private List<string> GetSelectOptionsText(By selectLocator)
    {
        var el = _driver.FindElements(selectLocator).FirstOrDefault();
        if (el == null) return new List<string>();

        var opts = el.FindElements(By.TagName("option"))
                     .Select(o => o.Text?.Trim() ?? string.Empty)
                     .ToList();
        return opts;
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
