using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class AdminUploadTests : BaseTest
    {
        [Fact]
        public void UploadValidFile_ShouldSucceed()
        {
            // Login
            var loginPage = new LoginPage(Driver);
            loginPage.GoTo()
                     .EnterEmail("admin@admin.com")
                     .EnterPassword("Admin@12345")
                     .Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
            wait.Until(d => d.Url.Contains("/admin/audittrails"));

            // Navigeer naar upload
            var uploadPage = new AdminUploadPage(Driver);
            uploadPage.GoTo();

            // --- Hardcoded file ---
            string relativePath = Path.Combine("..", "..", "..", "UI", "TestData", "validSeed.json");
            string uploadFile = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath));

            var fileInput = Driver.FindElement(By.Id("fileUpload"));
            fileInput.SendKeys(uploadFile);
            System.Threading.Thread.Sleep(500);

            uploadPage.ClickUpload();

            wait.Until(d => d.FindElement(By.CssSelector("p.text-green-500")).Displayed);

            Assert.True(uploadPage.IsUploadSuccessVisible(), "Valid file should show success message.");
        }

        [Fact]
        public void UploadInvalidFile_ShouldShowError()
        {
            // Login
            var loginPage = new LoginPage(Driver);
            loginPage.GoTo()
                     .EnterEmail("admin@admin.com")
                     .EnterPassword("Admin@12345")
                     .Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
            wait.Until(d => d.Url.Contains("/admin/audittrails"));

            var uploadPage = new AdminUploadPage(Driver);
            uploadPage.GoTo();

            // --- Hardcoded invalid file ---
            string relativePath = Path.Combine("..", "..", "..", "UI", "TestData", "invalidSeed.txt");
            string uploadFile = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath));

            var fileInput = Driver.FindElement(By.Id("fileUpload"));
            fileInput.SendKeys(uploadFile);
            System.Threading.Thread.Sleep(500);

            uploadPage.ClickUpload();

            wait.Until(d => d.FindElement(By.CssSelector("p.text-red-500")).Displayed);

            var error = uploadPage.GetErrorMessage();
            Assert.False(string.IsNullOrEmpty(error), "Invalid file should display an error message.");
        }
    }
}
