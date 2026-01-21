using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System.Threading;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;

public class GpViewResultsTests : BaseTest
{
    private const string AdminEmail = "admin@admin.com";
    private const string AdminPassword = "Admin@12345";

    private void LoginAsGp(string email, string password)
    {
        var loginPage = new LoginPage(Driver);
        loginPage.GoTo()
                 .EnterEmail(email)
                 .EnterPassword(password)
                 .Submit();
    }

    private void LoginAsAdmin()
    {
        var loginPage = new LoginPage(Driver);
        loginPage.GoTo()
                 .EnterEmail(AdminEmail)
                 .EnterPassword(AdminPassword)
                 .Submit();
    }

    [Fact]
    public void TC_HA_03_01_01_ViewResults_WithValidAccess_ShowsResults()
    {
        LoginAsGp("gp1@gp.com", "Gp@12345");

        var patientsPage = new PatientsPage(Driver);
        patientsPage.GoTo();

        int patientId = 7; // Patient met behandelrelatie
        patientsPage.ClickViewResults(patientId);

        var resultsPage = new ResultsPage(Driver);
        Assert.True(resultsPage.HasAccess());
        Assert.True(resultsPage.HasResults());
    }

    [Fact]
    public void TC_HA_03_01_02_AuditTrail_Logs_ViewingOfResults()
    {
        LoginAsGp("gp1@gp.com", "Gp@12345");

        var patientsPage = new PatientsPage(Driver);
        patientsPage.GoTo();

        int patientId = 7; // Patient met behandelrelatie
        patientsPage.ClickViewResults(patientId);

        LoginAsAdmin();
        var auditLogPage = new AuditLogPage(Driver);
        auditLogPage.GoTo();

        Assert.True(auditLogPage.HasAuditWithDetails("Onderzoeksresultaten bekeken"));
    }

    [Fact]
    public void TC_HA_03_01_03_ViewResults_WithValidAccess_NoResultsMessage()
    {
        LoginAsGp("gp1@gp.com", "Gp@12345");

        var patientsPage = new PatientsPage(Driver);
        patientsPage.GoTo();

        int patientId = 26; // Patient zonder onderzoeksresultaten
        patientsPage.ClickViewResults(patientId);

        var resultsPage = new ResultsPage(Driver);
        Assert.True(resultsPage.HasAccess());
        Assert.True(resultsPage.ShowsNoResultsMessage());
    }

    [Fact]
    public void TC_HA_03_02_01_ViewResults_NoAccess_ShowsError()
    {
        LoginAsGp("gp1@gp.com", "Gp@12345");

        int patientId = 4; // Patient zonder behandelrelatie

        Driver.Navigate().GoToUrl($"http://localhost:8080/generalpractitioner/patients/{patientId}/results");

        var resultsPage = new ResultsPage(Driver);
        Assert.False(resultsPage.HasAccess());
    }
}
