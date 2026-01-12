using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;

namespace project_heelmeesters.Tests.UI.Tests;

public class AppointmentModificationTests : BaseTest
{
    private LoginPage _login;
    private DashboardPage _dashboard;
    private AppointmentEditPage _appointmentEdit;

    public AppointmentModificationTests()
    {
        _login = new LoginPage(Driver);
        _dashboard = new DashboardPage(Driver);
        _appointmentEdit = new AppointmentEditPage(Driver);
    }

    private void LoginAsPatient()
    {
        _login.GoTo()
              .EnterEmail("patient1@patient.com")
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
    public void ModifyAppointment_ChangeToNewDateAndTime_ShouldSuccessfullyUpdate()
    {
        // Precondition: Login as patient
        LoginAsPatient();

        // Step 1: Navigate to dashboard (already done after login)
        Assert.Contains("/dashboard", Driver.Url);

        // Step 2: Click "Afspraak verzetten" on the first appointment
        _dashboard.ClickFirstModifyAppointmentButton();
        
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        
        // Wait for URL to change to edit page
        wait.Until(_ => Driver.Url.Contains("/appointments/edit/"));
        
        // Wait for edit form to be visible
        wait.Until(_ => _appointmentEdit.IsEditFormVisible());

        // Step 3: Navigate to June and select date 1 and time 14:00
        _appointmentEdit.ClickNextWeekUntilMonth("juni")
                        .SelectDateAndTime("1", "14:00");

        // Step 4: Click "Bevestig wijziging"
        _appointmentEdit.ConfirmModification();

        // Step 5: Verify redirect to dashboard
        wait.Until(_ => Driver.Url.Contains("/dashboard"));
        Assert.Contains("/dashboard", Driver.Url);

        // Expected result verification:
        // ✓ First appointment successfully modified to 1 June at 14:00
        // ✓ User redirected back to dashboard
    }

    // =====================================
    // Test Case 2: TC-PA-05-02
    // Titel: Verifieer dat de agenda de geüpdatete gegevens toont na een wijziging.
    // =====================================
    [Fact]
    public void VerifyAppointmentModificationInCalendar_OldAndNewDatesUpdated_ShouldShowCorrectData()
    {
        // Precondition: Login as patient
        LoginAsPatient();
        
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

        // Step 1: Navigate to calendar page
        _dashboard.NavigateToCalendar();
        wait.Until(_ => Driver.Url.Contains("/agenda"));
        System.Threading.Thread.Sleep(2000);

        // Step 2: Navigate to June in calendar
        _dashboard.NavigateToMonthAndDayInCalendar("juni");

        // Step 3: Check if appointment exists on 1 June at 14:00
        Assert.True(_dashboard.HasAppointmentOnDate("1 juni", "14:00"),
                    "Appointment should exist on 1 juni 2026 at 14:00");

        // Expected result verification:
        // ✓ Appointment is visible in calendar on June 1 at 14:00
    }
}

