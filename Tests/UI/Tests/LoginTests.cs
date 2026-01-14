using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System.Threading;
using Xunit;

namespace project_heelmeesters.Tests.Integration.Tests;

public class LoginTests : BaseTest
{
    // Testdata
    private const string InvalidEmail = "verkeerd@test.nl";
    private const string InvalidFormatEmail = "foutemail.com";
    private const string InvalidPassword = "foutwachtwoord";

    private LoginPage _login;

    public LoginTests()
    {
        _login = new LoginPage(Driver);
    }

    // =====================================
    // Positive Flow
    // =====================================
    [Fact]
    public void Login_WithValidCredentials_ShouldRedirectToDashboard()
    {
        _login.GoTo()
              .EnterEmail("patient1@patient.com")
              .EnterPassword("Patient@12345")
              .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        // De PageObject zorgt zelf dat het element clickable is
        // Check dat we op dashboard zijn
        Assert.Contains("/dashboard", Driver.Url);
    }

    // =====================================
    // Negative Flows
    // =====================================
    [Fact]
    public void Login_EmptyFields_ShouldShowRequiredError()
    {
        _login.GoTo()
              .Submit();

        Assert.True(_login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", _login.GetErrorMessage());
    }

    [Fact]
    public void Login_OnlyEmail_ShouldShowRequiredError()
    {
        _login.GoTo()
              .EnterEmail(InvalidEmail)
              .Submit();

        Assert.True(_login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", _login.GetErrorMessage());
    }

    [Fact]
    public void Login_OnlyPassword_ShouldShowRequiredError()
    {
        _login.GoTo()
              .EnterPassword(InvalidPassword)
              .Submit();

        Assert.True(_login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", _login.GetErrorMessage());
    }

    [Fact]
    public void Login_InvalidCredentials_ShouldShowInvalidCredentialsError()
    {
        _login.GoTo()
              .EnterEmail(InvalidEmail)
              .EnterPassword(InvalidPassword)
              .Submit();

        Assert.True(_login.IsErrorVisible());
        Assert.Equal("Invalid login details.", _login.GetErrorMessage());
    }

    [Fact]
    public void Login_InvalidEmailFormat_ShouldNotLeaveLoginPage()
    {
        _login.GoTo()
              .EnterEmail(InvalidFormatEmail)
              .EnterPassword(InvalidPassword)
              .Submit();

        // Blijft op login pagina
        Assert.Contains("/login", Driver.Url);
    }

    [Fact]
    public void Login_BlankEmailWithInvalidPassword_ShouldShowRequiredError()
    {
        _login.GoTo()
              .EnterPassword(InvalidPassword)
              .Submit();

        Assert.True(_login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", _login.GetErrorMessage());
    }

    [Fact]
    public void Login_BlankPasswordWithInvalidEmail_ShouldShowRequiredError()
    {
        _login.GoTo()
              .EnterEmail(InvalidEmail)
              .Submit();

        Assert.True(_login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", _login.GetErrorMessage());
    }
}