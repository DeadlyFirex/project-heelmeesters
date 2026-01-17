using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;

namespace project_heelmeesters.Tests.UI.Tests;

/// <summary>
/// Test suite voor het wijzigen van afspraken (User Story PA-05)
/// </summary>
public class AppointmentEditTests : BaseTest
{
    private LoginPage _login;
    private DashboardPage _dashboard;
    private AppointmentEditPage _appointmentEdit;

    public AppointmentEditTests()
    {
        _login = new LoginPage(Driver);
        _dashboard = new DashboardPage(Driver);
        _appointmentEdit = new AppointmentEditPage(Driver);
    }

    private void LoginAsPatient()
    {
        _login.GoTo()
              .EnterEmail("patient4@patient.com")
              .EnterPassword("Patient@12345")
              .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));
    }

    // =====================================
    // Test Case 1: TC-PA-05-01
    // Titel: Valideer het succesvol wijzigen van een bestaande afspraak naar een nieuwe datum/tijd.
    // =====================================
    [Fact]
    public void TC_PA_05_01_ModifyAppointment_ChangeToNewDateAndTime_ShouldSuccessfullyUpdate()
    {
        // Precondition: Login as patient
        LoginAsPatient();

        // Step 1: Navigate to dashboard (already done after login)
        Assert.Contains("/dashboard", Driver.Url);

        // Step 2: Click "Afspraak verzetten" button on the first appointment
        _dashboard.ClickFirstModifyAppointmentButton();
        
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        
        // Wait for URL to change to edit page
        wait.Until(_ => Driver.Url.Contains("/appointments/edit/"));
        
        // Wait for edit form to be visible
        wait.Until(_ => _appointmentEdit.IsEditFormVisible());
        
        // Wait for week navigation to be fully loaded
        wait.Until(_ => _appointmentEdit.IsWeekNavigationVisible());
        //System.Threading.Thread.Sleep(500); // Extra buffer

        // Step 3: Navigate to June and select day 1 at 14:00 on the edit page
        _appointmentEdit
            .NavigateToMonthAndDay("februari", "26")
            .SelectDateAndTime("26", "14:00 - 15:00");

        // Step 4: Click "Bevestig wijziging"
        _appointmentEdit.ConfirmModification();

        // Step 5: Verify redirect to dashboard
        wait.Until(_ => Driver.Url.Contains("/dashboard"));
        Assert.Contains("/dashboard", Driver.Url);
    }
    // =====================================
    // Test Case 2: TC-PA-05-02
    // Titel: Verifieer dat de agenda de geüpdatete gegevens toont na een wijziging.
    // =====================================
    [Fact]
    public void TC_PA_05_02_VerifyAppointmentModificationInCalendar_OldAndNewDatesUpdated_ShouldShowCorrectData()
    {
        // Precondition: Login as patient
        LoginAsPatient();
        
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

        // Step 1: Navigate directly to /agenda
        var agenda = new AgendaPage(Driver);
        agenda.GoTo();

        wait.Until(d => d.Url.Contains("/agenda"));
        Assert.Contains("/agenda", Driver.Url);

        // Step 2: Wait for calendar to load
        System.Threading.Thread.Sleep(2000);

        // Step 3: Navigate to June and ensure day 1 is visible
        agenda.NavigateToMonthAndDay("26", "februari", "2026");

        // Step 4: Check if there is an appointment on February 26 at 14:00
        var appointment = agenda.FindAppointmentOnDate("26", "02", "2026", "13:00 - 14:00");
        Assert.True(appointment != null,
                    "Should have an appointment on February 26, at 14:00");

        // Expected result verification:
        // ✓ Successfully navigated to March 2 in calendar
        // ✓ Appointment is visible at 14:00
    }
}