using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests;
public class EmployeeManagementTests : BaseTest
{
    [Fact]
    public void TC_SB_01_01_01_AND_TC_SB_01_02_01_ActivateAndDeactivateEmployee()
    {
        // Arrange – login als administrator
        var login = new LoginPage(Driver);
        login.GoTo()
                .EnterEmail("admin@admin.com")
                .EnterPassword("Admin@12345")
                .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.Url.Contains("/admin/audittrails"));

        // navigate to employee management page
        var employeePage = new EmployeeManagementPage(Driver);
        employeePage.GoTo();

        int userId = 1; 

        if (employeePage.IsEmployeeActive(userId))
        {
            employeePage.ToggleEmployee(userId);
            employeePage.WaitUntilEmployeeStatus(userId, false);
            Assert.False(employeePage.IsEmployeeActive(userId), "Employee is not deactivated");
        }

        employeePage.ToggleEmployee(userId);
        employeePage.WaitUntilEmployeeStatus(userId, true);
        Assert.True(employeePage.IsEmployeeActive(userId), "Employee is not activated");

        employeePage.ToggleEmployee(userId);
        employeePage.WaitUntilEmployeeStatus(userId, false);
        Assert.False(employeePage.IsEmployeeActive(userId), "Employee is not deactivated after cleanup");
    }
    [Fact]
    public void TC_SB_01_01_02_PatientCanNotHaveAccesToEmployeeManagmentPage()
    {
        var login = new LoginPage(Driver);
        login.GoTo()
                .EnterEmail("patient1@patient.com")
                .EnterPassword("Patient@12345")
                .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.Url.Contains("/patient/dashboard"));

        // Act – try opening employee management page
        Driver.Navigate().GoToUrl("http://localhost:55050/admin/employeemanage");

        // Assert – patiënt can not access employee management page
        Assert.False(Driver.Url.Contains("/admin/employeemanage"),
            "Patiënt can not access employee management page");
    }
    [Fact]
    public void TC_SB_01_02_02_InactiveEmployeeCanNotLogin()
    {
        int userId = 31;
        string userEmail = "gp1@gp.com";
        string userPassword = "Gp@12345";
        string adminEmail = "admin@admin.com";
        string adminPassword = "Admin@12345";

        var adminLogin = new LoginPage(Driver);
        adminLogin.GoTo()
                    .EnterEmail(adminEmail)
                    .EnterPassword(adminPassword)
                    .Submit();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.Url.Contains("/admin/audittrails"));

        var employeePage = new EmployeeManagementPage(Driver);
        employeePage.GoTo();

        if (employeePage.IsEmployeeActive(userId))
        {
            employeePage.ToggleEmployee(userId);
            employeePage.WaitUntilEmployeeStatus(userId, false);
            Assert.False(employeePage.IsEmployeeActive(userId), "Medewerker is not deactivated");
        }

        Driver.Navigate().GoToUrl("http://localhost:55050/login");
        var loginPage = new LoginPage(Driver);
        loginPage.EnterEmail(userEmail)
                    .EnterPassword(userPassword)
                    .Submit();

        var inactivePage = new InactivePage(Driver);
        inactivePage.WaitUntilVisible();
        Assert.Contains("/inactive", Driver.Url);
    }
}
