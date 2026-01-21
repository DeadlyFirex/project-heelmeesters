using Microsoft.AspNetCore.Routing;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;
public class RoleManagmentTests : BaseTest
{
    private const string AdminEmail = "admin@admin.com";
    private const string AdminPassword = "Admin@12345";
    private const string PatientEmail = "patient1@patient.com";
    private const string PatientPassword = "Patient@12345";

    [Fact]
    public void TC_SB_03_01_01_SysteemAdminCanChangeRoles()
    {
        var login = new LoginPage(Driver);

        login.GoTo()
                .EnterEmail(AdminEmail)
                .EnterPassword(AdminPassword)
                .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/admin/audittrails"));

        var roleManagmentPage = new RoleManagmentPage(Driver);
        roleManagmentPage.GoTo();

        int userId = 1;
        string roleName = "Huisarts";

        roleManagmentPage.AddRoleToUser(userId, roleName);

        Assert.True(
            roleManagmentPage.UserHasRole(userId, roleName),
            "The role for the user is not added"
        );

        roleManagmentPage.GoTo();

        Assert.True(
            roleManagmentPage.UserHasRole(userId, roleName),
            "the role is not saved"
        );

        roleManagmentPage.RemoveRoleFromUser(userId, roleName);

        Assert.False(roleManagmentPage.UserHasRole(userId, roleName));
    }
    [Fact]
    public void TC_SB_03_02_01()
    {
        var login = new LoginPage(Driver);

        login.GoTo()
                .EnterEmail(PatientEmail)
                .EnterPassword(PatientPassword)
                .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.Url.Contains("/patient/dashboard"));

        new RoleManagmentPage(Driver).GoTo();

        Assert.DoesNotContain("/admin/employeemanage", Driver.Url);
    }
}