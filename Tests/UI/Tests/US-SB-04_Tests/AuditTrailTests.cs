using project_heelmeesters.Tests.Integration.Base;
using project_heelmeesters.Tests.UI.Pages;

namespace project_heelmeesters.Tests.Integration.Tests;

public class AuditTrailTests : BaseTest
{
    private readonly LoginPage _login;
    private readonly AuditTrailPage _audit;

    public AuditTrailTests()
    {
        _login = new LoginPage(Driver);
        _audit = new AuditTrailPage(Driver);
    }

    // =========================================================
    // TC-SB-04-01
    // Titel: Audittrail kunnen inzien als systeembeheerder
    // =========================================================
    [Fact]
    public void AuditTrail_ShouldShowAuditOverview_ForAdmin()
    {
        // Arrange & Act
        _login.GoTo()
              .EnterEmail("admin@admin.com")
              .EnterPassword("Admin@12345")
              .Submit();

        Thread.Sleep(500);

        _audit.GoTo();

        Console.WriteLine(Driver.Url);


        // Assert
        Assert.True(_audit.IsLoaded());

    }
}