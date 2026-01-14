using Microsoft.AspNetCore.Routing;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{

    public class RoleManagmentTests : BaseTest
    {
        [Fact]
        public void TC_SB_03_01_01_Systeembeheerder_Kan_Rol_Wijzigen()
        {
            // Arrange – login als systeembeheerder
            var login = new LoginPage(Driver);

            login.GoTo()
                 .EnterEmail("admin@admin.com")
                 .EnterPassword("Admin@12345")
                 .Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.Url.Contains("/admin/audittrails"));

            // Act – navigeer naar role management
            var roleManagmentPage = new RoleManagmentPage(Driver);
            roleManagmentPage.GoTo();

            int userId = 1;
            string roleName = "Huisarts";

            // 1️⃣ Rol toevoegen
            roleManagmentPage.AddRoleToUser(userId, roleName);

            // Assert – rol toegevoegd
            Assert.True(
                roleManagmentPage.UserHasRole(userId, roleName),
                "De rol van de gebruiker is niet toegevoegd"
            );

            // 2️⃣ Pagina herladen → persistentie check
            roleManagmentPage.GoTo();

            Assert.True(
                roleManagmentPage.UserHasRole(userId, roleName),
                "De rol is niet persistent opgeslagen"
            );

            roleManagmentPage.RemoveRoleFromUser(userId, roleName);

            Assert.False(roleManagmentPage.UserHasRole(userId, roleName));
        }
        [Fact]
        public void TC_SB_03_02_01()
        {
            // Arrange – login als patient
            var login = new LoginPage(Driver);

            login.GoTo()
                 .EnterEmail("patient1@patient.com")
                 .EnterPassword("Patient@12345")
                 .Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.Url.Contains("/patient/dashboard"));

            // Act – probeer adminpagina te openen
            Driver.Navigate().GoToUrl("http://localhost:55050/admin/employeemanage");

            // Assert – toegang geweigerd
            Assert.DoesNotContain("/admin/employeemanage", Driver.Url);

            // Alternatief indien 403-pagina bestaat:
            // Assert.Contains("403", Driver.PageSource);
        }
    }
}
