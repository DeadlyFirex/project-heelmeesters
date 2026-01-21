using AngleSharp.Dom;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using Xunit;
using static System.Net.WebRequestMethods;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class GPMedicalRecordTests : BaseTest
    {
        // Testdata
        private const string GPEmail = "gp1@gp.com";
        private const string GPPassword = "Gp@12345";

        private LoginPage _login;
        private CreateMedicalRecordPage _dossierPage;

        public GPMedicalRecordTests()
        {
            _login = new LoginPage(Driver);
            _dossierPage = new CreateMedicalRecordPage(Driver);
        }

        // ---------------------------
        // Private helper for login
        // ---------------------------
        private void LoginAsGP()
        {
            _login.GoTo()
                  .EnterEmail(GPEmail)
                  .EnterPassword(GPPassword)
                  .Submit();

            // Wait for dashboard
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.Url.Contains("/generalpractitioner/dashboard"));
        }


        // =====================================
        // Testcases
        // =====================================

        [Fact(DisplayName = "TC-HA-05-01-01: Navigeren naar dossierpagina via dashboard")]
        public void TC_HA_05_01_01_NavigateToDossierPage()
        {
            LoginAsGP();

            _dossierPage.GoTo();

            Assert.Equal("http://localhost:55050/medicalrecord/create", Driver.Url);
        }

        [Fact(DisplayName = "TC-HA-05-02-01: Een item toevoegen aan een dossier")]
        public void TC_HA_05_02_01_AddItemToDossier()
        {
            LoginAsGP();

            // Open dossierpagina
            _dossierPage.GoTo();

            // Selecteer eerste patiënt/dossier
            _dossierPage.SelectPatientByIndex(0);

            // Vul een nieuw item in
            _dossierPage.EnterDescription("Nieuwe klacht: hoofdpijn")
                         .EnterDiagnoses("Diagnose: spanningshoofdpijn")
                         .EnterMedicalReports("Verslag: patiënt advise gekregen over rust en hydratatie")
                         .SubmitForm();

            // Controleer success message
            var successMsg = _dossierPage.GetSuccessMessageText();
            Assert.NotNull(successMsg);
            Assert.Contains("Medisch dossier succesvol aangevuld!", successMsg, StringComparison.OrdinalIgnoreCase);
        }
    }
}