using project_heelmeesters.Server.Services;

public class PasswordServiceTests
{
    private readonly PasswordService _service = new PasswordService();

    [Fact]
    public void Hash_ShouldContainSaltAndHash()
    {
        var hash = _service.Hash("Test123!");
        Assert.Contains(".", hash);
    }

    [Fact]
    public void Verify_CorrectPassword_ShouldReturnTrue()
    {
        var hash = _service.Hash("Test123!");
        var result = _service.Verify("Test123!", hash);
        Assert.True(result);
    }

    [Fact]
    public void Verify_WrongPassword_ShouldReturnFalse()
    {
        var hash = _service.Hash("Test123!");
        var result = _service.Verify("Wrong!", hash);
        Assert.False(result);
    }
}
