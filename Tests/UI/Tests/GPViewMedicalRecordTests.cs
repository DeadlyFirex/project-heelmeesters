using OpenQA.Selenium.Support.UI;
using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;
using Xunit;

namespace project_heelmeesters.Tests.UI.Tests
{
    public class GPViewMedicalRecordTests : BaseTest
    {
        private const string GPEmail = "gp1@gp.com";
        private const string GPPassword = "Gp@12345";

        private const string AdminEmail = "admin@admin.com";
        private const string AdminPassword = "Admin@12345";

        private readonly LoginPage _loginPage;
        private readonly AuditLogPage _auditLogPage;
        private readonly PatientsPage _patientsPage;
        private readonly MedicalRecordPage _medicalRecordPage;

        public GPViewMedicalRecordTests()
        {
            _loginPage = new LoginPage(Driver);
            _auditLogPage = new AuditLogPage(Driver);
            _patientsPage = new PatientsPage(Driver);
            _medicalRecordPage = new MedicalRecordPage(Driver);
        }

        private void LoginAsGP(string? email = null, string? password = null)
        {
            _loginPage.GoTo()
                      .EnterEmail(email ?? GPEmail)
                      .EnterPassword(password ?? GPPassword)
                      .Submit();
        }

        private void LoginAsAdmin()
        {
            _loginPage.GoTo()
                     .EnterEmail(AdminEmail)
                     .EnterPassword(AdminPassword)
                     .Submit();
        }

        [Fact(DisplayName = "TC-HA-04-01-01: Medische gegevens correct bij geldige toegang")]
        public void GP_Can_View_Medical_Records()
        {
            LoginAsGP();

            _patientsPage.GoTo();
            _patientsPage.ClickViewMedicalRecord(patientId: 3); // Patient met behandelrelatie

            Assert.True(_medicalRecordPage.IsMedicalRecordVisible());
            Assert.True(_medicalRecordPage.IsMedicalRecordCollapsed());
            
            _medicalRecordPage.ToggleFirstMedicalRecord();

            Assert.False(_medicalRecordPage.IsMedicalRecordCollapsed());
            Assert.True(_medicalRecordPage.IsMedicalRecordExpanded());
        }

        [Fact(DisplayName = "TC-HA-04-01-02: Audit trail registreert inzage medische dossiers")]
        public void GP_MedicalRecordAccess_IsLoggedInAuditTrail()
        {
            LoginAsGP();

            _patientsPage.GoTo();
            _patientsPage.ClickViewMedicalRecord(patientId: 3);

            LoginAsAdmin();
            _auditLogPage.GoTo();

            Assert.True(_auditLogPage.HasAuditWithDetails("Medisch dossier bekeken"));
        }

        [Fact(DisplayName = "TC-HA-04-01-03: Patiënt heeft geen eigen medisch dossier")]
        public void GP_PatientWithoutMedicalRecord_ShowsNoRecordsMessage()
        {
            LoginAsGP("gp2@gp.com", GPPassword); // GP met een patient zonder dossier

            _patientsPage.GoTo();
            _patientsPage.ClickViewMedicalRecord(patientId: 30); // Patient zonder medisch dossier

            Assert.False(_medicalRecordPage.IsMedicalRecordVisible());
            Assert.True(_medicalRecordPage.IsNoMedicalRecordMessageShown());
        }

        [Fact(DisplayName = "TC-HA-04-02-01: Systeem weigert inzage zonder behandelrelatie")]
        public void GP_Cannot_View_Record_WithoutTreatmentRelation()
        {
            LoginAsGP();

            _patientsPage.GoTo();
            _patientsPage.ClickViewMedicalRecord(patientId: 3);
            _medicalRecordPage.GoToUrlWithQuery("?patientId=4"); // Patient zonder behandelrelatie

            Assert.True(_medicalRecordPage.IsAccessDeniedShown());
        }
    }
}