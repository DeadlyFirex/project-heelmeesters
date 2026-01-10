using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;

namespace project_heelmeesters.Tests.UI.Tests.US_AD_02_Tests;

public class DeclarationsTests : BaseTest
{
    private const string AdminEmail = "administration@administration.com";
    private const string AdminPassword = "Admin@12345";

    [Fact]
    public void TC_AD_02_01_Declaratielijst_Bekijken()
    {
        // 1. Log in met de juiste gegevens
        new LoginPage(Driver).GoTo()
                 .EnterEmail("administration@administration.com")
                 .EnterPassword("Admin@12345")
                 .Submit();

        var declPage = new DeclarationPage(Driver);

        // 2. Dashboard bereiken
        declPage.GoToDashboard();

        // 3. Klik op de navigatieknop in de header
        declPage.ClickDeclarationsNavigation();

        // Assert: Controleer of de tabel geladen is
        Assert.True(declPage.IsTableDisplayed(), "De declaratielijst is niet geladen.");
    }

    [Fact]
    public void TC_AD_02_02_Declaratie_Versturen()
    {
        // 1. Log in
        new LoginPage(Driver).GoTo()
                 .EnterEmail(AdminEmail)
                 .EnterPassword(AdminPassword)
                 .Submit();

        var declPage = new DeclarationPage(Driver);

        // 2 & 3. Navigatie via de Header
        declPage.GoToDashboard()
                .ClickDeclarationsNavigation();

        // 4. Klik op 'Versturen'
        declPage.ClickSubmitOnFirstAvailable();

        // Assert
        var statuses = declPage.GetAllStatuses();
        Assert.Contains("Ingediend", statuses);
    }
}