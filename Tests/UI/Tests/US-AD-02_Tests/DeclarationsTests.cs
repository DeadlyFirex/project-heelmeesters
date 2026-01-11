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
        new LoginPage(Driver).GoTo()
                    .EnterEmail("administration@administration.com")
                    .EnterPassword("Admin@12345")
                    .Submit();

        var declPage = new DeclarationPage(Driver);

        declPage.GoToDashboard();

        declPage.ClickDeclarationsNavigation();

        Assert.True(declPage.IsTableDisplayed(), "De declaratielijst is niet geladen.");
    }

    [Fact]
    public void TC_AD_02_02_Declaratie_Versturen()
    {
        new LoginPage(Driver).GoTo()
                    .EnterEmail(AdminEmail)
                    .EnterPassword(AdminPassword)
                    .Submit();

        var declPage = new DeclarationPage(Driver);
        Driver.Manage().Window.Maximize();

        declPage.GoToDashboard().ClickDeclarationsNavigation();

        int clickedRowIndex = declPage.ClickSubmitOnFirstAvailable();

        declPage.WaitForStatusToChange(clickedRowIndex, "Ingediend");

        var statuses = declPage.GetAllStatuses();
        Assert.Equal("Ingediend", statuses[clickedRowIndex], ignoreCase: true);
    }
}