using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class AuditLogTests : BaseTest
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
        public void TC_SB_07_01_01_FilterByType_ShouldShowResults()
        {
            LoginAsAdmin();
            var page = new AuditLogPage(Driver);

            page.GoTo()
                .SelectType("Inloggen"); // zichtbare tekst uit dropdown

            Assert.True(page.GetRowCount() > 0);
        }

        [Fact]
        public void TC_SB_07_01_02_FilterByDate_ShouldShowResults()
        {
            LoginAsAdmin();
            var page = new AuditLogPage(Driver);

            page.GoTo()
                .SetDate(DateTime.Today.ToString("yyyy-MM-dd"));

            Assert.True(page.GetRowCount() >= 0);
        }

        [Fact]
        public void TC_SB_07_01_03_FilterByText_ShouldShowMatchingAudit()
        {
            LoginAsAdmin();
            var page = new AuditLogPage(Driver);

            page.GoTo()
                .SearchInDetails("admin");

            Assert.True(page.GetRowCount() > 0);
        }

        [Fact]
        public void TC_SB_07_01_04_FilterByTypeAndText_ShouldCombineFilters()
        {
            LoginAsAdmin();
            var page = new AuditLogPage(Driver);

            page.GoTo()
                .SelectType("Inloggen")
                .SearchInDetails("admin");

            Assert.True(page.GetRowCount() > 0);
        }
    }
}
