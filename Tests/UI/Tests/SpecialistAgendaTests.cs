using AngleSharp.Dom;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using System.Linq;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;

public class SpecialistAgendaTests : BaseTest
{

    // =====================================
    // TC-SP-02-01-01: Agenda page loads correctly
    // =====================================
    [Fact]
    public void TC_SP_02_01_01_Agenda_page_loads_correctly()
    {
        // login as Specialist
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("specialist2@specialist.com")
             .EnterPassword("Specialist@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        var page = new AgendaPage(Driver);
        page.GoTo();

        Assert.Contains("/agenda", Driver.Url);
    }

    // =====================================
    // TC-SP-02-01-02:Agenda_page_gives_403
    // =====================================
    [Fact]
    public void TC_SP_02_01_02_Agenda_page_gives_403()
    {
        // login as GP
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("gp1@gp.com")
             .EnterPassword("Gp@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        var page = new AgendaPage(Driver);
        page.GoToWithoutWait();

        wait.Until(d => d.Url.Contains("/forbidden"));

        var msg = Driver.FindElement(By.Id("403"));
        Assert.False(string.IsNullOrEmpty(msg.Text), "Expected message on 403 page.");
    }

    // =====================================
    // TC-SP-02-01-03:Agenda_shows_appointment
    // =====================================
    [Fact]
    public void TC_SP_02_01_03_Agenda_shows_appointment()
    {
        // login as Specialist
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("specialist2@specialist.com")
             .EnterPassword("Specialist@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        var page = new AgendaPage(Driver);
        page.GoTo();

        page.WeekForward();

        var events = page.GetAppointments();

        Assert.NotEmpty(events);
    }

    // =====================================
    // TC-SP-02-01-05:Appointment_shows_date_time_patient
    // =====================================
    [Fact]
    public void TC_SP_02_01_05_Appointment_shows_date_time_patient()
    {
        // login as Specialist
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("specialist2@specialist.com")
             .EnterPassword("Specialist@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        var page = new AgendaPage(Driver);
        page.GoTo();

        page.WeekForward();

        var events = page.GetAppointments();

        var selectedEvent = page.ParseAppointment(events.First());

        Assert.NotEqual(DateTime.MinValue, selectedEvent.Date);
        Assert.False(string.IsNullOrWhiteSpace(selectedEvent.TimeRange));
        Assert.False(string.IsNullOrWhiteSpace(selectedEvent.Accomplice));
    }

    // =====================================
    // TC-SP-02-01-06:Agenda_shows_no_appointments_message
    // =====================================
    [Fact]
    public void TC_SP_02_01_06_Agenda_shows_no_appointments_message()
    {
        // login as Specialist
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("specialist13@specialist.com")
             .EnterPassword("Specialist@12345")
             .Submit();


        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        var page = new AgendaPage(Driver);
        page.GoTo();

        var msg = Driver.FindElement(By.Id("error-message-no-appointments"));

        Assert.False(string.IsNullOrEmpty(msg.Text), "Expected an error message on this page");
    }

    // =====================================
    // TC-SP-02-01-04:Agenda_shows_appointments
    // =====================================
    [Fact]
    public void TC_SP_02_01_04_Agenda_shows_appointments()
    {
        // login as Specialist
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("specialist2@specialist.com")
             .EnterPassword("Specialist@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        var page = new AgendaPage(Driver);
        page.GoTo();

        page.WeekForward();

        var events = page.GetAppointments();

        Assert.True(events.Count() >= 2, "Expected at least 2 events in the agenda.");
    }
}