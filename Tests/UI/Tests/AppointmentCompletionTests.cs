using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using System.Linq;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;

public class AppointmentCompletionTests : BaseTest
{
    private void LoginAsSpecialist()
    {
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("specialist11@specialist.com")
             .EnterPassword("Specialist@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));
    }

    // =====================================
    // TC-SP-06-01-01: 
    // =====================================
    [Fact]
    public void TC_SP_06_01_01_Navigate_to_completion_page_via_popup()
    {
        LoginAsSpecialist();

        var agenda = new AgendaPage(Driver);
        agenda.GoTo();

        // click an appointment
        agenda.GetAppointments().First().Click();

        // click Complete in popup
        agenda.ClickCompleteInPopup();

        var completionPage = new AppointmentCompletionPage(Driver);

        Assert.True(completionPage.IsLoaded());
    }

    // =====================================
    // TC-SP-06-02-01: 
    // =====================================
    [Fact]
    public void TC_SP_06_02_01_Appointment_details_are_visible()
    {
        LoginAsSpecialist();

        var agenda = new AgendaPage(Driver);
        agenda.GoTo();
        agenda.GetAppointments().First().Click();
        agenda.ClickCompleteInPopup();

        var completionPage = new AppointmentCompletionPage(Driver);

        Assert.True(completionPage.AppointmentDetailsAreVisible());
    }

    // =====================================
    // TC-SP-06-03-01: 
    // =====================================
    [Fact]
    public void TC_SP_06_03_01_Complete_button_is_visible()
    {
        LoginAsSpecialist();

        var agenda = new AgendaPage(Driver);
        agenda.GoTo();
        agenda.GetAppointments().First().Click();
        agenda.ClickCompleteInPopup();

        var completionPage = new AppointmentCompletionPage(Driver);

        Assert.True(completionPage.CompleteButtonIsVisible());
    }

    // =====================================
    // TC-SP-06-04-01: 
    // =====================================
    [Fact]
    public void TC_SP_06_04_01_Status_changes_after_completion()
    {
        LoginAsSpecialist();

        var agenda = new AgendaPage(Driver);
        agenda.GoTo();
        agenda.WeekBackward();
        agenda.WeekBackward();
        agenda.GetAppointments().First().Click();
        agenda.ClickCompleteInPopup();

        var completionPage = new AppointmentCompletionPage(Driver);

        completionPage.EnterNotes("Afspraak succesvol afgerond")
                      .CompleteAppointment();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(_ => completionPage.GetCompletionStatus() == "Ja");

        Assert.Equal("Ja", completionPage.GetCompletionStatus());
    }

    // =====================================
    // TC-SP-06-05-01: 
    // =====================================
    [Fact]
    public void TC_SP_06_05_01_Billing_information_is_sent_after_completion()
    {
        LoginAsSpecialist();

        var agenda = new AgendaPage(Driver);
        agenda.GoTo();
        agenda.WeekBackward();

        var appointment = agenda.GetAppointments().First();
        var appointmentDetails = agenda.ParseAppointment(appointment); // save details for comparison in declarations later
        appointment.Click();
        agenda.ClickCompleteInPopup();

        var completionPage = new AppointmentCompletionPage(Driver);

        completionPage.EnterNotes("Factureerbaar consult")
                      .CompleteAppointment();

        Assert.Equal("Ja", completionPage.GetCompletionStatus());

        var logoutButton = Driver.FindElement(By.XPath("/html/body/div/header/div/div[2]/button"));
        logoutButton.Click();

        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("administration@administration.com")
             .EnterPassword("Admin@12345")
             .Submit();

        var declarationPage = new DeclarationPage(Driver);
        declarationPage.ClickDeclarationsNavigation();

        var declarationExists = declarationPage.DeclarationExistsForAppointment(
            appointmentDetails.Date,
            appointmentDetails.Accomplice,
            appointmentDetails.Specialism,
            appointmentDetails.Treatment
        );

        Assert.True(
            declarationExists,
            "Expected a declaration to be created for the completed appointment, but none was found."
        );
    }
}
