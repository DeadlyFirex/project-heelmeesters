using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;
public class SpecialistDashboardTests : BaseTest
{
    private const string SpecialistEmail = "specialist1@specialist.com";
    private const string SpecialistPassword = "Specialist@12345";

    private readonly SpecialistDashboardPage _dashboard;

    public SpecialistDashboardTests()
    {
        // ensure the specialist is logged in before each test
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail(SpecialistEmail)
             .EnterPassword(SpecialistPassword)
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/specialist/dashboard") || d.Url.Contains("/dashboard"));

        _dashboard = new SpecialistDashboardPage(Driver);
        // make sure header/title is visible
        _dashboard.GoTo();
    }

    // =====================================
    // TC-SP-01-01: Login as specialist and redirect to dashboard
    // =====================================
    [Fact]
    public void TC_SP_01_01_Login_As_Specialist_Should_Redirect_To_Dashboard()
    {
        // URL check
        Assert.True(Driver.Url.Contains("/specialist/dashboard") || Driver.Url.Contains("/dashboard"),
            $"Expected to be on dashboard after login, actual URL: {Driver.Url}");

        // Dashboard POM validation
        Assert.True(_dashboard.IsAtDashboard(), "Expected dashboard page title to confirm Specialist dashboard.");
        var title = _dashboard.GetDashboardTitle();
        Assert.Contains("Specialist", title, StringComparison.OrdinalIgnoreCase);
    }

    // =====================================
    // TC-SP-01-02: Verify navigation buttons on dashboard
    // =====================================
    [Fact]
    public void TC_SP_01_02_Dashboard_Should_Show_Navigation_Buttons()
    {
        _dashboard.GoTo();

        Assert.True(_dashboard.IsAgendaVisible(), "Agenda button should be visible on the specialist dashboard.");
        Assert.True(_dashboard.IsDossiersVisible(), "Dossiers button should be visible on the specialist dashboard.");
        Assert.True(_dashboard.IsTreatmentsVisible(), "Behandelingen button should be visible on the specialist dashboard.");

        // Ensure they are clickable
        _dashboard.OpenAgenda();
        _dashboard.GoTo();

        _dashboard.OpenDossiers();
        _dashboard.GoTo();

        _dashboard.OpenTreatments();
        _dashboard.GoTo();
    }
}
