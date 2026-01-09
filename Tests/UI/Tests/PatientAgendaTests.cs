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
    // TC-SP-02-01-01: Agenda page loads correctly
    // =====================================
    [Fact]
    public void TC_SP_02_01_01_Agenda_page_loads_correctly()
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

    
}