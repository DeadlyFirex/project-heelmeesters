using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using System;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class SpecialistCreateMedicalRecordTests : BaseTest
    {
        // Testdata
        private const string SpecialistEmail = "specialist1@specialist.com";
        private const string SpecialistPassword = "Specialist@12345";

        private LoginPage _login;
        private CreateMedicalRecordPage _createPage;

        public SpecialistCreateMedicalRecordTests()
        {
            _login = new LoginPage(Driver);
            _createPage = new CreateMedicalRecordPage(Driver);
        }

        // ---------------------------
        // Private helper for login
        // ---------------------------
        private void LoginAsSpecialist()
        {
            _login.GoTo()
                  .EnterEmail(SpecialistEmail)
                  .EnterPassword(SpecialistPassword)
                  .Submit();

            // Wait for dashboard
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.Url.Contains("/specialist/dashboard"));
        }

        // =====================================
        // Positive Flows
        // =====================================

        [Fact(DisplayName = "TC-SP-08-01-01: Navigeren naar dossieraanmaakpagina via dashboard")]
        public void TC_SP_08_01_01_NavigateToCreatePage()
        {
            LoginAsSpecialist();

            _createPage.GoTo();

            Assert.True(_createPage.IsAtCreatePage());
        }

        [Fact(DisplayName = "TC-SP-08-02-01: Dossier succesvol aanmaken")]
        public void TC_SP_08_02_01_CreateMedicalRecordSuccessfully()
        {
            LoginAsSpecialist();

            _createPage.GoTo()
                       .SelectPatientByIndex(1)
                       .EnterDescription("Patient has mild symptoms")
                       .EnterDiagnoses("Diagnosis: mild cold")
                       .EnterMedicalReports("Report: initial consultation")
                       .SubmitForm();

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            wait.Until(d => !string.IsNullOrEmpty(_createPage.GetSuccessMessageText()));

            Assert.NotNull(_createPage.GetSuccessMessageText());
            Assert.Contains("successfully", _createPage.GetSuccessMessageText(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact(DisplayName = "TC-SP-08-03-01: Validatie van verplichte velden bij aanmaken dossier")]
        public void TC_SP_08_03_01_ValidationRequiredFields()
        {
            LoginAsSpecialist();

            _createPage.GoTo()
                       .SubmitForm();

            var successMsg = _createPage.GetSuccessMessageText();
            Assert.Null(successMsg);
        }

        // =====================================
        // Negative Flows
        // =====================================

        [Fact(DisplayName = "TC-SP-08-01-02: Niet-specialist kan dossieraanmaakpagina niet openen")]
        public void TC_SP_08_01_02_NonSpecialistCannotAccessCreatePage()
        {
            // Login as patient
            _login.GoTo()
                  .EnterEmail("patient1@patient.com")
                  .EnterPassword("Patient@12345")
                  .Submit();

            // Ga naar de create page
            _createPage.GoToUnauthorized();


            var forbiddenHeader = Driver.FindElement(By.Id("403"));
            Assert.True(forbiddenHeader.Displayed);
        }

        [Fact(DisplayName = "TC-SP-08-02-02: Proberen dossier aan te maken zonder patiënt selecteren")]
        public void TC_SP_08_02_02_CreateWithoutSelectingPatient_ShouldNotCreateRecord()
        {
            LoginAsSpecialist();

            _createPage.GoTo()
                       .EnterDescription("Some description")
                       .EnterDiagnoses("Some diagnosis")
                       .SubmitForm();

            // Omdat de select 'required' heeft, zal HTML5 het submitten blokkeren
            // Daarom is er geen success message
            var successMsg = _createPage.GetSuccessMessageText();
            Assert.Null(successMsg);
        }
    }
}
