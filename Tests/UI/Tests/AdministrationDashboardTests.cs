using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using Xunit;

namespace project_heelmeesters.Tests.Integration.Tests;

public class AdministrationDashboardTests : BaseTest
{
    // ---- Testdata ----
    private const string AdminEmail = "administration@administration.com";
    private const string AdminPassword = "Admin@12345";

    private const string PatientEmail = "patient1@patient.com";
    private const string PatientPassword = "Patient@12345";

    private LoginPage _login;
    private AdministrationAppointmentsPage _dashboard;

    public AdministrationDashboardTests()
    {
        _login = new LoginPage(Driver);
        _dashboard = new AdministrationAppointmentsPage(Driver);
    }

    // =========================================================
// TC-AD-01-01-01
// Titel: Afspraak succesvol annuleren
// =========================================================
[Fact]
public void TC_AD_01_01_01_CancelAppointment_ShouldRemoveFromList()
{
    // Preconditie: ingelogd als admin
    _login.GoTo()
          .EnterEmail(AdminEmail)
          .EnterPassword(AdminPassword)
          .Submit();

    var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
    wait.Until(d => d.Url.Contains("/administration/appointments"));

    // Navigeer naar dashboard
    _dashboard.GoTo();

    // --- Kies een specifieke afspraak (eerste op huidige pagina) ---
    var appointmentId = _dashboard.GetAppointmentIdAtIndex(0);
    Assert.True(appointmentId > 0, "Geen afspraak beschikbaar om te annuleren.");

    // Klik Annuleer
    _dashboard.ClickCancelForAppointment(0);

    // Bevestiging dialoog simuleren
    try
    {
        Driver.SwitchTo().Alert().Accept();
    }
    catch (NoAlertPresentException)
    {
        // geen alert aanwezig, doorgaan
    }

    // --- Wacht tot afspraak verdwenen is, ongeacht pagina ---
    wait.Until(d => !_dashboard.IsAppointmentVisible(appointmentId));

    // Controleer dat afspraak daadwerkelijk weg is
    Assert.False(_dashboard.IsAppointmentVisible(appointmentId), $"Afspraak {appointmentId} is nog zichtbaar.");

    // Functioneel verwacht: tijdslot vrij + mail verstuurd
    // (Mail verificatie buiten scope UI-test)
}

    // =========================================================
    // TC-AD-01-03-01
    // Titel: Afsprakenlijst bekijken werkt correct
    // =========================================================
    [Fact]
    public void TC_AD_01_03_01_ViewAppointmentsList_ShouldDisplayList()
    {
        _login.GoTo()
              .EnterEmail(AdminEmail)
              .EnterPassword(AdminPassword)
              .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/administration/appointments"));

        _dashboard.GoTo();

        var count = _dashboard.GetAppointmentCount();

        Assert.True(count > 0);
        Assert.False(_dashboard.IsNoAppointmentsVisible());
    }

    // =========================================================
    // TC-AD-01-03-03
    // Titel: Niet-administratiemedewerker mag dashboard niet openen
    // =========================================================
    [Fact]
    public void TC_AD_01_03_03_NonAdmin_ShouldGet403()
    {
        _login.GoTo()
              .EnterEmail(PatientEmail)
              .EnterPassword(PatientPassword)
              .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        // Navigeer handmatig naar admin dashboard
        Driver.Navigate().GoToUrl("http://localhost:55050/administration/appointments");

        wait.Until(d => d.PageSource.Contains("403") || d.Url.Contains("/forbidden"));

        Assert.True(
            Driver.PageSource.Contains("403") ||
            Driver.Url.Contains("forbidden"),
            "Expected 403 error or forbidden page."
        );
    }
}
