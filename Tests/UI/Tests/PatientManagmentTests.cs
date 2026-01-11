using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class PatientManagementTests : BaseTest
    {
        private void LoginAsAdmin()
        {
            var loginPage = new LoginPage(Driver);
            loginPage.GoTo()
                     .EnterEmail("admin@admin.com")
                     .EnterPassword("Admin@12345")
                     .Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
            wait.Until(d => d.Url.Contains("/dashboard"));
        }

        // =============================================
        // Filters
        // =============================================

        [Fact]
        public void TC_SB_06_01_01_FilterById_ShouldShowCorrectPatient()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .FilterById("20");

            Assert.True(page.IsPatientDisplayed(20));
        }

        [Fact]
        public void TC_SB_06_01_02_FilterByName_ShouldShowCorrectPatient()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .FilterByName("Geesje Vlug");

            Assert.True(page.IsPatientDisplayed(4));
        }

        [Fact]
        public void TC_SB_06_01_03_FilterByEmail_ShouldShowCorrectPatient()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .FilterByEmail("patient16@patient.com");

            Assert.True(page.IsPatientDisplayed(1));
        }

        // =============================================
        // Pagination
        // =============================================

        [Fact]
        public void TC_SB_06_01_04_PaginationNext_ShouldShowNextPage()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .GoToNextPage();

            // Controleer dat er rijen aanwezig zijn op de volgende pagina
            Assert.True(Driver.FindElements(By.CssSelector("table tbody tr")).Count > 0);
        }

        [Fact]
        public void TC_SB_06_01_05_PaginationPrevious_ShouldShowPreviousPage()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .GoToNextPage() // eerst naar volgende pagina
                .GoToPreviousPage(); // dan terug

            // Controleer dat rijen aanwezig zijn op eerste pagina
            Assert.True(Driver.FindElements(By.CssSelector("table tbody tr")).Count > 0);
        }

        // =============================================
        // Anonimiseren / verwijderen
        // =============================================
        /*
        [Fact]
        public void TC_SB_06_01_06_AnonymizePatient_ShouldRemovePatient()
        {
        }

        // Extra scenario: Filter + Anonimiseren gecombineerd
        [Fact]
        public void TC_SB_06_01_07_FilterThenAnonymize_ShouldRemovePatient()
        {
        }
        */
    }
}
