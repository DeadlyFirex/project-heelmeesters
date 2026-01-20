using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class PatientViewMedicalRecordTests : BaseTest
    {
        private const string PatientEmail = "patient1@patient.com";
        private const string PatientPassword = "Patient@12345";

        private readonly LoginPage _loginPage;
        private readonly MedicalRecordPage _medicalRecordPage;

        public PatientViewMedicalRecordTests()
        {
            _loginPage = new LoginPage(Driver);
            _medicalRecordPage = new MedicalRecordPage(Driver);
        }

        private void LoginAsPatient(string email, string password)
        {
            _loginPage.GoTo()
                      .EnterEmail(email)
                      .EnterPassword(password)
                      .Submit();
        }

        [Fact(DisplayName = "TC-PA-07-01-01: Eigen medisch dossier wordt getoond")]
        public void Patient_Can_View_Own_Medical_Record()
        {
            LoginAsPatient(PatientEmail, PatientPassword);

            _medicalRecordPage.GoTo();

            Assert.True(_medicalRecordPage.IsMedicalRecordVisible());
            Assert.True(_medicalRecordPage.IsMedicalRecordCollapsed());
        }

        [Fact(DisplayName = "TC-PA-07-01-02: Patiënt heeft geen eigen medisch dossier")]
        public void Patient_With_No_Records_Shows_NoRecordsMessage()
        {
            LoginAsPatient("patient30@patient.com", PatientPassword);

            _medicalRecordPage.GoTo();

            Assert.False(_medicalRecordPage.IsMedicalRecordVisible());
            Assert.True(_medicalRecordPage.IsNoMedicalRecordMessageShown());
        }

        [Fact(DisplayName = "TC-PA-07-02-01: Medisch dossier wordt gestructureerd getoond")]
        public void Medical_Record_Displays_Correctly_When_Expanded()
        {
            LoginAsPatient(PatientEmail, PatientPassword);

            _medicalRecordPage.GoTo();
            _medicalRecordPage.ToggleFirstMedicalRecord();

            Assert.False(_medicalRecordPage.IsMedicalRecordCollapsed());
            Assert.True(_medicalRecordPage.IsMedicalRecordExpanded());
        }

        [Fact(DisplayName = "TC-PA-07-03-01: Patiënt probeert dossier van andere patiënt te openen")]
        public void Patient_Cannot_View_Other_Patient_Record()
        {
            LoginAsPatient(PatientEmail, PatientPassword);

            _medicalRecordPage.GoToUrlWithQuery("?patientId=2"); // andere patient

            Assert.True(_medicalRecordPage.IsAccessDeniedShown());
        }
    }
}

