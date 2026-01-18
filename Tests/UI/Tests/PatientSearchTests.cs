using Microsoft.AspNetCore.Routing;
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
    public void TC_HA_01_01_01_SearchPatient_ByNameAndBirthdate_ShouldReturnExpectedPatient()
    {
        _searchPage.GoTo();

        _searchPage.SearchByNameOrId("Jansen");

        _searchPage.SearchByBirthDate("27-3-1991");

        var patients = _searchPage.GetPatients();

        // Assert: minstens één patiënt matcht **naam én geboortedatum**
        Assert.True(
            patients.Any(p =>
                p.FullName.Contains("Jansen", StringComparison.OrdinalIgnoreCase) &&
                p.BirthDate.Contains("27-3-1991")
            ),
            "Expected at least one patient with name 'Jansen' AND birthdate '27-03-1991' to be present."
        );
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
