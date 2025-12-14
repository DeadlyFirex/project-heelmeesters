using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;

namespace project_heelmeesters.Tests.Integration.Tests;

public class RegisterTests : BaseTest
{
    private string RandomEmail() => $"test{new Random().Next(10000, 99999)}@test.com";

    // ===== HAPPY FLOWS =====

    [Fact]
    public void Register_Patient_WithValidData_ShouldSucceed()
    {
        var register = new RegisterPage(Driver);
        var uniqueEmail = RandomEmail();

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", uniqueEmail, "P@ss12345")
                .SelectGender("Man")
                .FillPatientFields("1990-01-01", "3", "2")
                .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        Assert.False(register.IsErrorVisible(), "Er mag geen foutmelding zijn na succesvolle registratie.");
        Assert.Contains("/dashboard", Driver.Url);
    }

    [Fact]
    public void Register_Staff_WithValidData_ShouldSucceed()
    {
        var register = new RegisterPage(Driver);
        var uniqueEmail = RandomEmail();

        register.GoTo()
                .SelectRole("Medewerker")
                .FillBasics("Anna", "De Vries", uniqueEmail, "P@ss12345")
                .SelectGender("Vrouw")
                .FillBigNumber("12345678901")
                .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        Assert.False(register.IsErrorVisible(), "Er mag geen foutmelding zijn na succesvolle registratie.");
        Assert.Contains("/dashboard", Driver.Url);
    }

    // ===== UNHAPPY FLOWS =====

    [Fact]
    public void Register_EmptyFields_ShouldShowError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .Submit();

        Assert.True(register.IsErrorVisible(), "Foutmelding verwacht bij lege velden.");
    }

    [Fact]
    public void Register_InvalidEmail_ShouldShowError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", "invalidemail", "P@ss123")
                .SelectGender("Man")
                .FillPatientFields("1990-01-01", "3", "1")
                .Submit();

        Assert.Contains("/register", Driver.Url);
    }

    [Fact]
    public void Register_PasswordsDoNotMatch_ShouldShowError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", RandomEmail(), "P@ss12345");

        // Confirm password mismatch
        var confirm = Driver.FindElement(By.Id("confirm_password"));
        confirm.Clear();
        confirm.SendKeys("Different123");

        register.SelectGender("Man")
                .FillPatientFields("1990-01-01", "3", "1")
                .Submit();

        Assert.True(register.IsErrorVisible());
        Assert.Contains("wachtwoord", register.GetErrorMessage(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Register_PatientDateOfBirth_ShouldShowError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", RandomEmail(), "P@ss12345")
                .SelectGender("Man")
                // geen dokter geselecteerd
                .Submit();

        Assert.True(register.IsErrorVisible());
        Assert.Contains("Geboortedatum", register.GetErrorMessage(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Register_StaffMissingBIG_ShouldShowError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Medewerker")
                .FillBasics("Anna", "De Vries", RandomEmail(), "P@ss12345")
                .SelectGender("Vrouw")
                // geen BIG nummer
                .Submit();

        Assert.True(register.IsErrorVisible());
        Assert.Contains("Er ging iets mis bij de registratie", register.GetErrorMessage(),
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Register_MissingGender_ShouldShowError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", RandomEmail(), "P@ss12345")
                .FillPatientFields("1990-01-01", "3", "1")
                // geen gender geselecteerd
                .Submit();

        Assert.True(register.IsErrorVisible());
        Assert.Contains("Geslacht is verplicht", register.GetErrorMessage(),
            StringComparison.OrdinalIgnoreCase);
    }
}
