using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;

namespace project_heelmeesters.Tests.Integration.Tests;

public class RegisterTests : BaseTest
{
    private string RandomEmail() => $"test{Guid.NewGuid():N}@test.com";

    // ===== HAPPY FLOWS =====

    [Fact]
    public void Register_Patient_WithValidData_ShouldSucceed()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", RandomEmail(), "P@ss12345")
                .SelectGender("Man")
                .FillPatientFields("1990-01-01", "31", "2")
                .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        Assert.Contains("/dashboard", Driver.Url);
        Assert.False(register.IsErrorVisible());
    }

    [Fact]
    public void Register_Staff_WithValidData_ShouldSucceed()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Medewerker")
                .FillBasics("Anna", "De Vries", RandomEmail(), "P@ss12345")
                .SelectGender("Vrouw")
                .FillBigNumber("12345578006")
                .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        Assert.Contains("/dashboard", Driver.Url);
        Assert.False(register.IsErrorVisible());
    }

    // ===== UNHAPPY FLOWS =====

    [Fact]
    public void Register_EmptyFields_ShouldShowFieldErrors()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .Submit();

        Assert.True(register.HasFieldError("firstName"));
        Assert.True(register.HasFieldError("lastName"));
        Assert.True(register.HasFieldError("email"));
        Assert.True(register.HasFieldError("password"));
    }

    [Fact]
    public void Register_InvalidEmail_ShouldShowEmailError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", "invalidemail@2", "P@ss12345")
                .SelectGender("Man")
                .FillPatientFields("1990-01-01", "31", "1")
                .Submit();

        Assert.Contains("/register", Driver.Url);
        Assert.True(register.WaitForFieldError("email"));

    }

    [Fact]
    public void Register_PasswordsDoNotMatch_ShouldShowConfirmPasswordError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", RandomEmail(), "P@ss12345");

        // mismatch via POM-vriendelijke manier
        Driver.FindElement(By.Id("confirm_password")).Clear();
        Driver.FindElement(By.Id("confirm_password")).SendKeys("Different123");

        register.SelectGender("Man")
                .FillPatientFields("1990-01-01", "31", "1")
                .Submit();

        Assert.True(register.HasFieldError("confirm_password"));
        Assert.Contains("wachtwoord", register.GetFieldError("confirm_password"),
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Register_PatientMissingDateOfBirth_ShouldShowDobError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", RandomEmail(), "P@ss12345")
                .SelectGender("Man")
                // geen geboortedatum, huisarts, verzekeraar
                .Submit();

        Assert.True(register.HasFieldError("dob"));
    }

    [Fact]
    public void Register_PatientMissingDoctor_ShouldShowDoctorError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", RandomEmail(), "P@ss12345")
                .SelectGender("Man")
                .Submit();

        Assert.False(string.IsNullOrEmpty(register.GetSelectError("Kies huisarts")));
    }

    [Fact]
    public void Register_StaffMissingBIG_ShouldShowBigNumberError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Medewerker")
                .FillBasics("Anna", "De Vries", RandomEmail(), "P@ss12345")
                .SelectGender("Vrouw")
                .Submit();

        Assert.True(register.HasFieldError("big"));
    }

    [Fact]
    public void Register_MissingGender_ShouldShowGenderError()
    {
        var register = new RegisterPage(Driver);

        register.GoTo()
                .SelectRole("Patiënt")
                .FillBasics("Jan", "Jansen", RandomEmail(), "P@ss12345")
                .FillPatientFields("1990-01-01", "31", "1")
                .Submit();

        Assert.True(register.WaitForFieldError("gender"));
    }
}
