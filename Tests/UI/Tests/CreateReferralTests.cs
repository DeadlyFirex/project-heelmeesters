using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using System.Linq;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;

public class CreateReferralTests : BaseTest
{
    // Replace these with valid test accounts in your environment if different
    private const string GpEmail = "gp3@gp.com";
    private const string GpPassword = "Gp@12345";

    private const string PatientEmail = "patient1@patient.com";
    private const string PatientPassword = "Patient@12345";

    // =====================================
    // TC-HA-02-01-01: General Practitioner can successfully create a referral
    // =====================================
    [Fact]
    public void TC_HA_02_01_01_CreateReferral_ValidInputs_ShouldSucceed()
    {
        // login as GP
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail(GpEmail)
             .EnterPassword(GpPassword)
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/generalpractitioner/dashboard"));

        var page = new CreateReferralPage(Driver);
        page.GoTo()
            .SelectFirstPatient()
            .SelectFirstSpecialism()
            .SelectFirstTreatment()
            .EnterReferralReason("Automated test referral")
            .SubmitReferral();

        var msg = page.GetSuccessMessageText();
        Assert.True(msg.Contains("succesvol"), $"Expected success message to contain 'succesvol', but got: {msg}");
    }

    // =====================================
    // TC-HA-02-02-01: General Practitioner cannot submit referral without selecting a specialism
    // =====================================
    [Fact]
    public void TC_HA_02_02_01_CreateReferral_WithoutSpecialism_ShouldFail()
    {
        // login as GP
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail(GpEmail)
             .EnterPassword(GpPassword)
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/generalpractitioner/dashboard"));

        var page = new CreateReferralPage(Driver);
        page.GoTo()
            .SelectFirstPatient()
            .EnterReferralReason("Reason but no specialism");

        // Submit should not be enabled because specialism not selected
        Assert.False(page.IsSubmitEnabled(), "Submit button should be disabled when specialism is not selected.");
    }

    // Currently no outdated referral test data available so TODO: add outdated referral in testdata
    // =====================================
    // TC-HA-02-03-01: Patient cannot use outdated referral to create an appointment
    // =====================================
    // is naar mijn idee buiten scope van deze tests
/*    [Fact]
    public void TC_HA_02_03_01_CreateAppointment_WithOutdatedReferral_ShouldFail()
    {
        // login as patient
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail(PatientEmail)
             .EnterPassword(PatientPassword)
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/patient/dashboard"));

        var apage = new CreateAppointmentPage(Driver);
        apage.GoTo();

        var referralOptions = apage.GetReferralOptionsText();

        // TODO: Replace with actual old referral text that should not appear
        const string oldReferralText = "";

        Assert.DoesNotContain(referralOptions, r => r.Contains(oldReferralText, StringComparison.OrdinalIgnoreCase));
    }*/
}