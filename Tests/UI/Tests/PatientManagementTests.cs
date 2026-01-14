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
            wait.Until(d => d.Url.Contains("/admin/audittrails"));
        }

        // =========================
        // Filters
        // =========================
        [Fact]
        public void TC_SB_06_01_01_FilterById_ShouldShowCorrectPatient()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .FilterById("16");

            Assert.True(page.IsPatientDisplayed(16));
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

        // =========================
        // Pagination
        // =========================
        [Fact]
        public void TC_SB_06_01_04_PaginationNext_ShouldShowNextPage()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .GoToNextPage();

            Assert.True(Driver.FindElements(By.CssSelector("table tbody tr")).Count > 0);
        }

        [Fact]
        public void TC_SB_06_01_05_PaginationPrevious_ShouldShowPreviousPage()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .GoToNextPage()
                .GoToPreviousPage();

            Assert.True(Driver.FindElements(By.CssSelector("table tbody tr")).Count > 0);
        }

        // =========================
        // Anonymize
        // =========================
        [Fact]
        public void TC_SB_06_01_06_AnonymizePatient_ShouldRemovePatient()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .AnonymizePatient(22);

            Assert.False(page.IsPatientDisplayed(22));
        }

        [Fact]
        public void TC_SB_06_01_07_FilterThenAnonymize_ShouldRemovePatient()
        {
            LoginAsAdmin();
            var page = new PatientManagementPage(Driver);

            page.GoTo()
                .FilterById("21");

            Assert.True(page.IsPatientDisplayed(21));

            page.AnonymizePatient(21);

            Assert.False(page.IsPatientDisplayed(21));
        }
    }
}
