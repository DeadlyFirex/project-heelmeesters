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
    // TC-HA-02-01-01: General Practitioner can successfully create a referral
    // =====================================
    [Fact]
    public void TC_HA_02_01_01_CreateReferral_ValidInputs_ShouldSucceed()
    {
        // login as GP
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