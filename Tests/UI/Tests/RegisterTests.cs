using OpenQA.Selenium;
using System;
using System.Threading;
using Tests.UiTests.Base;
using Tests.UiTests.Pages;
using Xunit;

namespace Tests.UiTests.Tests
{
    public class RegisterTests : BaseTest
    {
        private string RandomEmail() => $"test{new Random().Next(10000, 99999)}@test.com";

        // ===== HAPPY FLOWS =====

        [Fact]
        public void Register_Patient_WithValidData_ShouldSucceed()
        {
            var register = new RegisterPage(Driver);
            register.GoTo();

            var uniqueEmail = RandomEmail();

            register.SelectRole("Patiënt");
            register.FillBasics("Jan", "Jansen", uniqueEmail, "P@ss123");
            register.SelectGender("Man");
            register.FillPatientFields("1990-01-01", "2"); // bestaande dokter
            register.Submit();

            Thread.Sleep(1000);

            Assert.False(register.IsErrorVisible(), "Er mag geen foutmelding zijn na succesvolle registratie.");
            Assert.Contains("/dashboard", Driver.Url);
        }

        [Fact]
        public void Register_Staff_WithValidData_ShouldSucceed()
        {
            var register = new RegisterPage(Driver);
            register.GoTo();

            var uniqueEmail = RandomEmail();

            register.SelectRole("Medewerker");
            register.FillBasics("Anna", "De Vries", uniqueEmail, "P@ss123");
            register.SelectGender("Vrouw");
            register.FillBigNumber("12345678901");
            register.Submit();

            Thread.Sleep(1000);

            Assert.False(register.IsErrorVisible(), "Er mag geen foutmelding zijn na succesvolle registratie.");
            Assert.Contains("/dashboard", Driver.Url);
        }

        // ===== UNHAPPY FLOWS =====

        [Fact]
        public void Register_EmptyFields_ShouldShowError()
        {
            var register = new RegisterPage(Driver);
            register.GoTo();

            register.SelectRole("Patiënt");
            register.Submit();

            Thread.Sleep(500);

            Assert.True(register.IsErrorVisible(), "Foutmelding verwacht bij lege velden.");
        }

        [Fact]
        public void Register_InvalidEmail_ShouldShowError()
        {
            var register = new RegisterPage(Driver);
            register.GoTo();

            register.SelectRole("Patiënt");
            register.FillBasics("Jan", "Jansen", "invalidemail", "P@ss123");
            register.SelectGender("Man");
            register.FillPatientFields("1990-01-01", "2");
            register.Submit();

            Thread.Sleep(500);

            Assert.Contains("/register", Driver.Url);
        }

        [Fact]
        public void Register_PasswordsDoNotMatch_ShouldShowError()
        {
            var register = new RegisterPage(Driver);
            register.GoTo();

            register.SelectRole("Patiënt");
            register.FillBasics("Jan", "Jansen", RandomEmail(), "P@ss123");

            // confirm password mismatch
            var confirm = Driver.FindElement(By.Id("confirm_password"));
            confirm.Clear();
            confirm.SendKeys("Different123");

            register.SelectGender("Man");
            register.FillPatientFields("1990-01-01", "2");
            register.Submit();

            Thread.Sleep(500);

            Assert.True(register.IsErrorVisible());
            Assert.Contains("wachtwoord", register.GetErrorMessage(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void Register_PatientMissingDoctor_ShouldShowError()
        {
            var register = new RegisterPage(Driver);
            register.GoTo();

            register.SelectRole("Patiënt");
            register.FillBasics("Jan", "Jansen", RandomEmail(), "P@ss123");
            register.SelectGender("Man");

            // geen dokter geselecteerd
            register.Submit();

            Thread.Sleep(500);

            Assert.True(register.IsErrorVisible());
            Assert.Contains("huisarts", register.GetErrorMessage(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void Register_StaffMissingBIG_ShouldShowError()
        {
            var register = new RegisterPage(Driver);
            register.GoTo();

            register.SelectRole("Medewerker");
            register.FillBasics("Anna", "De Vries", RandomEmail(), "P@ss123");
            register.SelectGender("Vrouw");

            // geen BIG nummer
            register.Submit();

            Thread.Sleep(500);

            Assert.True(register.IsErrorVisible());
            Assert.Contains("Er ging iets mis bij de registratie", register.GetErrorMessage(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void Register_MissingGender_ShouldShowError()
        {
            var register = new RegisterPage(Driver);
            register.GoTo();

            register.SelectRole("Patiënt");
            register.FillBasics("Jan", "Jansen", RandomEmail(), "P@ss123");
            register.FillPatientFields("1990-01-01", "2");

            // geen gender geselecteerd
            register.Submit();

            Thread.Sleep(500);

            Assert.True(register.IsErrorVisible());
            Assert.Contains("Er ging iets mis bij de registratie", register.GetErrorMessage(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
