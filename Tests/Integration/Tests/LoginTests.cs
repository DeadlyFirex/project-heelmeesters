using System.Threading;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using Xunit;

namespace project_heelmeesters.Tests.Integration.Tests;

public class LoginTests : BaseTest
{
    // =====================================
    // Unhappy Flows
    // =====================================

    private readonly string InvalidEmail = "verkeerd@test.nl";
    private readonly string InvalidFormatEmail = "foutemail.com";
    private readonly string InvalidPassword = "foutwachtwoord";

    [Fact]
    public void Login_WithValidCredentials_ShouldRedirect()
    {
        //login gaat met data uit de seeder
        var login = new LoginPage(Driver);
        login.GoTo();

        login.EnterEmail("patient@patient.com");
        login.EnterPassword("patient");
        login.Submit();
        //sleep otherwise the assert runs before the redirect
        Thread.Sleep(1000);

        Assert.Contains("/dashboard", Driver.Url);
    }

    [Fact]
    public void Login_EmptyFields_ShouldShowError()
    {
        var login = new LoginPage(Driver);
        login.GoTo();
        login.Submit();

        Thread.Sleep(1000);

        Assert.True(login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", login.GetErrorMessage());
    }

    [Fact]
    public void Login_OnlyEmail_ShouldShowError()
    {
        var login = new LoginPage(Driver);
        login.GoTo();
        login.EnterEmail(InvalidEmail);
        login.Submit();

        Thread.Sleep(1000);

        Assert.True(login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", login.GetErrorMessage());
    }

    [Fact]
    public void Login_OnlyPassword_ShouldShowError()
    {
        var login = new LoginPage(Driver);
        login.GoTo();
        login.EnterPassword(InvalidPassword);
        login.Submit();

        Thread.Sleep(1000);

        Assert.True(login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", login.GetErrorMessage());
    }

    [Fact]
    public void Login_InvalidCredentials_ShouldShowError()
    {
        var login = new LoginPage(Driver);
        login.GoTo();
        login.EnterEmail(InvalidEmail);
        login.EnterPassword(InvalidPassword);
        login.Submit();

        Thread.Sleep(1000);

        Assert.True(login.IsErrorVisible());
        Assert.Equal("Invalid login details.", login.GetErrorMessage());
    }

    [Fact]
    public void Login_InvalidEmailFormat_ShouldShowError()
    {
        var login = new LoginPage(Driver);
        login.GoTo();
        login.EnterEmail(InvalidFormatEmail);
        login.EnterPassword(InvalidPassword);
        login.Submit();

        Thread.Sleep(1000);

        Assert.Contains("/login", Driver.Url);
    }

    [Fact]
    public void Login_BlankEmailWithInvalidPassword_ShouldShowError()
    {
        var login = new LoginPage(Driver);
        login.GoTo();
        login.EnterPassword(InvalidPassword);
        login.Submit();

        Thread.Sleep(1000);

        Assert.True(login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", login.GetErrorMessage());
    }

    [Fact]
    public void Login_BlankPasswordWithInvalidEmail_ShouldShowError()
    {
        var login = new LoginPage(Driver);
        login.GoTo();
        login.EnterEmail(InvalidEmail);
        login.Submit();

        Thread.Sleep(1000);

        Assert.True(login.IsErrorVisible());
        Assert.Equal("Vul e-mail en wachtwoord in", login.GetErrorMessage());
    }
}