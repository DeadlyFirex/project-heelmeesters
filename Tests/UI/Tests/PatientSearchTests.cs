using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using System.Linq;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;

public class PatientSearchTests : BaseTest
{
    private readonly PatientSearchPage _searchPage;

    public PatientSearchTests()
    {
        var login = new LoginPage(Driver);
        login.GoTo()
             .EnterEmail("gp3@gp.com")
             .EnterPassword("Gp@12345")
             .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/dashboard"));

        _searchPage = new PatientSearchPage(Driver);
    }

    // =====================================
    // TC-HA-01-01-01: Validate successful patient search and audit trail logging
    // =====================================
    [Fact]
    public void TC_HA_01_01_01_SearchPatient_ByNameBirthdateAndId_ShouldReturnExpectedPatient()
    {
        
        _searchPage.GoTo();

        // Search by last name
        _searchPage.SearchByNameOrId("Jansen");
        var patientsByName = _searchPage.GetPatients();
        Assert.True(patientsByName.Any(p => p.FullName.Contains("Jansen", StringComparison.OrdinalIgnoreCase) ||
                                           p.PatientNumber == "12"),
                    "Expected patient 'Jansen' or patient number '12' to be present after name search.");

        _searchPage.ClearSearch();

        // Search by birthdate
        _searchPage.SearchByBirthDate("27-3-1991");
        var patientsByBirth = _searchPage.GetPatients();
        Assert.True(patientsByBirth.Any(p => p.FullName.Contains("Jansen", StringComparison.OrdinalIgnoreCase) ||
                                             p.BirthDate.Contains("27-3-1991") ||
                                             p.PatientNumber == "12"),
                    "Expected patient 'Jansen' to be present after birthdate search.");

        _searchPage.ClearSearch();

        // Search by patient id
        _searchPage.SearchByNameOrId("12");
        var patientsById = _searchPage.GetPatients();
        Assert.True(patientsById.Any(p => p.PatientNumber == "12" ||
                                          p.FullName.Contains("Jansen", StringComparison.OrdinalIgnoreCase)),
                    "Expected patient with id '12' to be present after id search.");
    }

    // =====================================
    // TC-HA-01-02-01: Validate system response when patient does not exist
    // =====================================
    [Fact]
    public void TC_HA_01_02_01_SearchPatient_NonExistingPatient_ShouldShowNoResults()
    {
        _searchPage.GoTo();

        // Search by name that doesn't exist
        _searchPage.SearchByNameOrId("Onbekende Testgebruiker");
        Assert.True(_searchPage.GetPatientRowsCount() == 0 || _searchPage.GetNoResultsMessageText()?.Contains("Geen patiënten gevonden", StringComparison.OrdinalIgnoreCase) == true,
                    "Expected no results or explicit 'Geen patiënten gevonden' message after searching unknown name.");

        _searchPage.ClearSearch();

        // Search by fictitious birthdate
        _searchPage.SearchByBirthDate("31-02-1900");
        Assert.True(_searchPage.GetPatientRowsCount() == 0 || _searchPage.GetNoResultsMessageText()?.Contains("Geen patiënten gevonden", StringComparison.OrdinalIgnoreCase) == true,
                    "Expected no results or explicit 'Geen patiënten gevonden' message after searching fictitious birthdate.");

        _searchPage.ClearSearch();

        // Search by non-existent id
        _searchPage.SearchByNameOrId("22222");
        Assert.True(_searchPage.GetPatientRowsCount() == 0 || _searchPage.GetNoResultsMessageText()?.Contains("Geen patiënten gevonden", StringComparison.OrdinalIgnoreCase) == true,
                    "Expected no results or explicit 'Geen patiënten gevonden' message after searching non-existent id.");
    }
}
