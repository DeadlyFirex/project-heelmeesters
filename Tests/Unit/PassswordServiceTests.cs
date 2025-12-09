using Xunit;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Tests.Services
{
    public class PasswordServiceTests
    {
        private readonly PasswordService _service;

        public PasswordServiceTests()
        {
            _service = new PasswordService();
        }

        [Fact]
        public void Hash_ShouldReturnNonNullNonEmpty()
        {
            var password = "MySecret123!";
            var hash = _service.Hash(password);

            Assert.False(string.IsNullOrEmpty(hash));
            Assert.NotEqual(password, hash);
        }

        [Fact]
        public void Hash_ShouldGenerateDifferentHashesForSamePassword()
        {
            var password = "SamePassword";
            var hash1 = _service.Hash(password);
            var hash2 = _service.Hash(password);

            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void Verify_ShouldReturnTrueForCorrectPassword()
        {
            var password = "ValidPassword";
            var hash = _service.Hash(password);

            var result = _service.Verify(password, hash);
            Assert.True(result);
        }

        [Fact]
        public void Verify_ShouldReturnFalseForIncorrectPassword()
        {
            var password = "Password1";
            var hash = _service.Hash(password);

            var result = _service.Verify("WrongPassword", hash);
            Assert.False(result);
        }
    }
}
