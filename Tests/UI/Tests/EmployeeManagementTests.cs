using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class EmployeeManagementTests : BaseTest
    {
        [Fact]
        public void TC_SB_01_01_01_AND_TC_SB_01_02_01_Medewerker_Activeren_Deactiveren()
        {
            // Arrange – login als administrator
            var login = new LoginPage(Driver);
            login.GoTo()
                 .EnterEmail("admin@admin.com")
                 .EnterPassword("Admin@12345")
                 .Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Url.Contains("/admin/audittrails"));

            // Navigeer naar Employee Management
            var employeePage = new EmployeeManagementPage(Driver);
            employeePage.GoTo();

            int userId = 1; // Testuser

            // 1️⃣ Deactiveer medewerker als actief
            if (employeePage.IsEmployeeActive(userId))
            {
                employeePage.ToggleEmployee(userId);
                employeePage.WaitUntilEmployeeStatus(userId, false);
                Assert.False(employeePage.IsEmployeeActive(userId), "Medewerker is niet gedeactiveerd");
            }

            // 2️⃣ Activeer medewerker
            employeePage.ToggleEmployee(userId);
            employeePage.WaitUntilEmployeeStatus(userId, true);
            Assert.True(employeePage.IsEmployeeActive(userId), "Medewerker is niet geactiveerd");

            // 3️⃣ Cleanup: deactiveer opnieuw
            employeePage.ToggleEmployee(userId);
            employeePage.WaitUntilEmployeeStatus(userId, false);
            Assert.False(employeePage.IsEmployeeActive(userId), "Medewerker is niet gedeactiveerd na cleanup");
        }
        [Fact]
        public void TC_SB_01_01_02_Patient_Mag_Niet_Toegang_Hebben_Tot_Medewerkerbeheer()
        {
            // Arrange – login als patiënt
            var login = new LoginPage(Driver);
            login.GoTo()
                 .EnterEmail("patient1@patient.com")
                 .EnterPassword("Patient@12345")
                 .Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Url.Contains("/patient/dashboard"));

            // Act – probeer Employee Management te openen
            Driver.Navigate().GoToUrl("http://localhost:55050/admin/employeemanage");

            // Assert – patiënt mag geen toegang
            Assert.False(Driver.Url.Contains("/admin/employeemanage"),
                "Patiënt mag geen toegang hebben tot Medewerkerbeheer");
        }
        [Fact]
        public void TC_SB_01_02_02_InactieveMedewerkerKanNietInloggen()
        {
            int userId = 31;
            string userEmail = "gp1@gp.com";
            string userPassword = "Gp@12345";

            // 1️⃣ Admin login en deactiveer medewerker
            var adminLogin = new LoginPage(Driver);
            adminLogin.GoTo()
                      .EnterEmail("admin@admin.com")
                      .EnterPassword("Admin@12345")
                      .Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Url.Contains("/admin/audittrails"));

            var employeePage = new EmployeeManagementPage(Driver);
            employeePage.GoTo();

            if (employeePage.IsEmployeeActive(userId))
            {
                employeePage.ToggleEmployee(userId);
                employeePage.WaitUntilEmployeeStatus(userId, false);
                Assert.False(employeePage.IsEmployeeActive(userId), "Medewerker is niet gedeactiveerd");
            }

            // 2️⃣ Login als de inactieve medewerker
            Driver.Navigate().GoToUrl("http://localhost:55050/login");
            var loginPage = new LoginPage(Driver);
            loginPage.EnterEmail(userEmail)
                     .EnterPassword(userPassword)
                     .Submit();

            // 3️⃣ Wacht en assert inactive pagina
            var inactivePage = new InactivePage(Driver);
            inactivePage.WaitUntilVisible();
            Assert.Contains("/inactive", Driver.Url);
        }

    }
}
