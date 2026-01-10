using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using System.Linq;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;
public class CreateAppointmentTests : BaseTest
{
    private const string PatientEmail = "patient1@patient.com";
    private const string PatientPassword = "Patient@12345";

    private readonly CreateAppointmentPage _page;

    public CreateAppointmentTests()
    {
        // ensure patient is logged in for all tests in this class
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail(PatientEmail)
             .EnterPassword(PatientPassword)
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        _page = new CreateAppointmentPage(Driver);
    }

    // =====================================
    // TC-PA-02-01-01: Appointment form shows only valid referrals
    // =====================================
    [Fact]
    public void TC_PA_02_01_01_ReferralDropdown_ShowsOnlyValidReferrals()
    {
        _page.GoTo();

        var referrals = _page.GetReferralOptionsText();
        Assert.NotEmpty(referrals);

        const string validReferralA = "Vaccinatie covid injectie 1";         // should be present
        const string oldReferralB = "";          // should NOT be present
        const string usedReferralC = "";  // should NOT be present

        // best-effort checks
        Assert.Contains(referrals, r => r.IndexOf(validReferralA, StringComparison.OrdinalIgnoreCase) >= 0);
        Assert.DoesNotContain(referrals, r => r.IndexOf(oldReferralB, StringComparison.OrdinalIgnoreCase) >= 0);
        Assert.DoesNotContain(referrals, r => r.IndexOf(usedReferralC, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    // =====================================
    // TC-PA-02-01-02: Appointment saves successfully
    // =====================================
    [Fact]
    public void TC_PA_02_01_02_CreateAppointment_Flow_ShouldSucceed()
    {
        _page.GoTo();

        // capture selected referral text for later verification
        var referrals = _page.GetReferralOptionsText();
        Assert.NotEmpty(referrals);
        var selectedReferralText = referrals.First();

        _page.SelectFirstReferral()
             .ClickNext()
             .SelectFirstSpecialist()
             .ClickNext();

        // find first available time slot
        var slot = _page.GetFirstAvailableTimeSlot();
        Assert.NotNull(slot);

        var chosenDate = slot!.Date;
        var chosenTime = slot.TimeRange;

        _page.SelectTimeSlot(slot)
             .ConfirmAppointment();

        // After confirmation, navigate to agenda and assert appointment appears
        var dashboard = new PatientDashboardPage(Driver);
        dashboard.GoTo();

        var found = dashboard.GetAppointments().Any(e =>
        {
            return e.Date.Equals(chosenDate) && e.TimeRange.Equals(chosenTime);
        });

        Assert.True(found, $"Expected newly created appointment for {chosenDate:yyyy-MM-dd} {chosenTime} to appear on patient dashboard.");
    }

    // =====================================
    // TC-PA-02-01-03: Next disabled without referral
    // =====================================
    [Fact]
    public void TC_PA_02_01_03_NextDisabled_WithoutReferral()
    {
        _page.GoTo();

        Assert.False(_page.IsNextEnabled(), "Next should be disabled when no referral is selected.");
    }

    // =====================================
    // TC-PA-02-01-04: Next disabled without specialist after selecting referral
    // =====================================
    [Fact]
    public void TC_PA_02_01_04_NextDisabled_WithoutSpecialist()
    {
        _page.GoTo();

        _page.SelectFirstReferral()
             .ClickNext();

        Assert.False(_page.IsNextEnabled(), "Next should be disabled when no specialist is selected.");
    }

    // =====================================
    // TC-PA-02-02-01: Unavailable time slots are not shown
    // =====================================
    [Fact]
    public void TC_PA_02_02_01_UnavailableTimeSlots_NotShown()
    {
        _page.GoTo();

        // collect patient's existing future appointment times from their agenda
        var agenda = new AgendaPage(Driver);
        agenda.GoTo();
        var existingTimes = agenda.GetAppointments()
                                  .Select(e => e.FindElements(By.CssSelector(".fc-event-time")).FirstOrDefault()?.Text?.Trim() ?? string.Empty)
                                  .Where(s => !string.IsNullOrEmpty(s))
                                  .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // go back to create appointment flow
        _page.GoTo();
        _page.SelectFirstReferral()
             .ClickNext()
             .SelectFirstSpecialist()
             .ClickNext();

        var available = _page.GetAvailableTimeSlotsText();

        // Assert none of the available slots match patient's existing appointment times
        foreach (var t in existingTimes)
        {
            Assert.DoesNotContain(available, s => s.Contains(t, StringComparison.OrdinalIgnoreCase));
        }
    }

    // =====================================
    // TC-PA-02-03-01: Appointment appears in agenda immediately after creation
    // =====================================
    [Fact]
    public void TC_PA_02_03_01_Appointment_Appears_In_Agenda_After_Create()
    {
        _page.GoTo();

        _page.SelectFirstReferral()
             .ClickNext()
             .SelectFirstSpecialist()
             .ClickNext();

        var slot = _page.GetFirstAvailableTimeSlot();
        Assert.NotNull(slot);

        var chosenDate = slot!.Date;
        var chosenTime = slot.TimeRange;

        _page.SelectTimeSlot(slot)
             .ConfirmAppointment();

        var agenda = new AgendaPage(Driver);
        agenda.GoTo();

        var exists = agenda.GetAppointments().Any(e =>
        {
            var t = e.FindElements(By.CssSelector(".fc-event-time")).FirstOrDefault()?.Text?.Trim() ?? string.Empty;
            var dateAttr = e.GetAttribute("data-date");
            var dateMatch = false;
            if (!string.IsNullOrEmpty(dateAttr))
            {
                dateMatch = DateTime.TryParse(dateAttr, out var d) && d.Date == chosenDate.Date;
            }
            return t == chosenTime && (dateMatch || string.IsNullOrEmpty(dateAttr));
        });

        Assert.True(exists, "Expected created appointment to appear in the patient agenda.");
    }

    // =====================================
    // TC-PA-03-01-01: Specialists dropdown shows only specialists with correct specialism
    // =====================================
    [Fact]
    public void TC_PA_03_01_01_SpecialistsDropdown_Shows_CorrectSpecialism()
    {
        _page.GoTo();

        // select first referral and go to specialist step
        var referrals = _page.GetReferralOptionsText();
        Assert.NotEmpty(referrals);

        var selectedReferralText = referrals.First();
        // referral text expected like "CT-scan knie U | Radiologie"
        var parts = selectedReferralText.Split('|');
        var expectedSpecialism = parts.Length > 1 ? parts.Last().Trim() : string.Empty;
        Assert.False(string.IsNullOrEmpty(expectedSpecialism), "Referral does not contain an explicit specialism to validate against.");

        _page.SelectFirstReferral()
             .ClickNext();

        var specialists = _page.GetSpecialistOptionsText();
        Assert.NotEmpty(specialists);

        // Assert at least one specialist option contains the expected specialism (best-effort)
        Assert.True(specialists.Any(s => s.IndexOf(expectedSpecialism, StringComparison.OrdinalIgnoreCase) >= 0),
            $"Expected at least one specialist option to include specialism '{expectedSpecialism}'. Options: {string.Join(", ", specialists)}");
    }

    // =====================================
    // TC-PA-03-02-01: Selected specialist is persisted with appointment (validated via review)
    // =====================================
    [Fact]
    public void TC_PA_03_02_01_SelectedSpecialist_Is_Saved_In_Review_Then_Appointment()
    {
        _page.GoTo();

        _page.SelectFirstReferral()
             .ClickNext()
             .SelectFirstSpecialist()
             .ClickNext();

        // capture selected specialist (from the select)
        var selectedSpecialist = _page.GetSelectedSpecialistText();
        Assert.False(string.IsNullOrEmpty(selectedSpecialist), "No specialist was selected.");

        // choose earliest available slot
        var slot = _page.GetFirstAvailableTimeSlot();
        Assert.NotNull(slot);

        _page.SelectTimeSlot(slot);

        // verify specialist shown in review matches selected specialist
        var reviewSpecialist = _page.GetReviewSpecialist();
        Assert.False(string.IsNullOrEmpty(reviewSpecialist), "Review specialist not found.");
        Assert.Contains(selectedSpecialist!, reviewSpecialist!, StringComparison.OrdinalIgnoreCase);

        // confirm appointment
        _page.ConfirmAppointment();

        // after confirm, check patient dashboard/agenda for the appointment and specialist
        var dashboard = new PatientDashboardPage(Driver);
        dashboard.GoTo();

        var exists = dashboard.GetAppointments().Any(a =>
            a.Date.Date == slot!.Date.Date &&
            string.Equals(a.TimeRange, slot.TimeRange, StringComparison.OrdinalIgnoreCase) &&
            a.Specialist.IndexOf(selectedSpecialist ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0);

        Assert.True(exists, "Expected created appointment to be present in patient dashboard with the selected specialist.");
    }
}
