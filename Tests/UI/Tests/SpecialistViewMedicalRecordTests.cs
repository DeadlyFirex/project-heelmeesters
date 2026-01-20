using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class SpecialistViewMedicalRecordTests : BaseTest
    {
        private const string SpecialistEmail = "specialist1@specialist.com";
        private const string SpecialistPassword = "Specialist@12345";

        private readonly LoginPage _loginPage;
        private readonly PatientsPage _patientsPage;
        private readonly MedicalRecordPage _medicalRecordPage;

        public SpecialistViewMedicalRecordTests()
        {
            _loginPage = new LoginPage(Driver);
            _patientsPage = new PatientsPage(Driver);
            _medicalRecordPage = new MedicalRecordPage(Driver);
        }

        private void LoginAsSpecialist(string? email = null, string? password = null)
        {
            _loginPage.GoTo()
                      .EnterEmail(email ?? SpecialistEmail)
                      .EnterPassword(password ?? SpecialistPassword)
                      .Submit();
        }

        [Fact(DisplayName = "TC-SP-08-01-01: Specialist kan medische gegevens bekijken")]
        public void Specialist_Can_View_Medical_Record_With_Access()
        {
            LoginAsSpecialist();

            _patientsPage.GoTo();
            _patientsPage.ClickViewMedicalRecord(patientId: 14); // patiënt met verwijzing / behandelrelatie

            Assert.True(_medicalRecordPage.IsMedicalRecordVisible());
            Assert.True(_medicalRecordPage.IsMedicalRecordCollapsed());

            _medicalRecordPage.ToggleFirstMedicalRecord();

            Assert.False(_medicalRecordPage.IsMedicalRecordCollapsed());
            Assert.True(_medicalRecordPage.IsMedicalRecordExpanded());
        }

        [Fact(DisplayName = "TC-SP-08-01-03: Specialist ziet melding bij geen dossier")]
        public void Specialist_Sees_NoMedicalRecord_Message()
        {
            LoginAsSpecialist("specialist12@specialist.com", SpecialistPassword);

            _patientsPage.GoTo();
            _patientsPage.ClickViewMedicalRecord(patientId: 30); // patiënt zonder dossier

            Assert.True(_medicalRecordPage.IsNoMedicalRecordMessageShown());
        }

        [Fact(DisplayName = "TC-SP-08-02-01: Specialist krijgt geen toegang zonder relatie")]
        public void Specialist_Cannot_View_Record_Without_Relation()
        {
            LoginAsSpecialist();

            _patientsPage.GoTo();
            _patientsPage.ClickViewMedicalRecord(patientId: 14);
            _medicalRecordPage.GoToUrlWithQuery("?patientId=15"); // geen verwijzing / relatie

            Assert.False(_medicalRecordPage.IsMedicalRecordVisible());
            Assert.True(_medicalRecordPage.IsAccessDeniedShown());
        }
    }
}