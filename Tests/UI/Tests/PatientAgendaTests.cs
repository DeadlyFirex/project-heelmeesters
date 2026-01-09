using AngleSharp.Dom;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using System.Linq;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;

public class PatientAgendaTests : BaseTest
{

    // =====================================
    // TC-SP-01-01-01: Agenda page loads correctly
    // =====================================
    [Fact]
    public void TC_PA_01_01_01_Agenda_page_loads_correctly()
    {
        // login as Patient
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("patient1@patient.com")
             .EnterPassword("Patient@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        var page = new AgendaPage(Driver);
        page.GoTo();

        Assert.Contains("/agenda", Driver.Url);
    }

    // =====================================
    // TC-PA-01-01-02:Agenda_page_gives_403
    // =====================================
    [Fact]
    public void TC_PA_01_01_02_Agenda_page_gives_403()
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
    // TC-PA-01-01-03:Agenda_shows_appointment
    // =====================================
    [Fact]
    public void TC_PA_01_01_03_Agenda_shows_appointment()
    {
        // login as Patient
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("patient1@patient.com")
             .EnterPassword("Patient@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.Url.Contains("/dashboard"));

        var page = new AgendaPage(Driver);
        page.GoTo();

        wait.Until(d => d.Url.Contains("/dashboard"));

        Assert.Contains("/agenda", Driver.Url);
    }
}