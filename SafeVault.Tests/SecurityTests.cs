using SafeVault.Models;
using SafeVault.Services;
using Xunit;

namespace SafeVault.Tests;

public class SecurityTests
{
    [Fact]
    public void PasswordService_ShouldHashPassword()
    {
        var service = new PasswordService();

        var user = new User
        {
            Username = "testuser"
        };

        string password = "StrongPass@123";

        string hash = service.HashPassword(user, password);

        Assert.NotEqual(password, hash);
        Assert.NotEmpty(hash);
    }

    [Fact]
    public void PasswordService_ShouldVerifyCorrectPassword()
    {
        var service = new PasswordService();

        var user = new User
        {
            Username = "testuser"
        };

        string password = "StrongPass@123";

        user.PasswordHash = service.HashPassword(user, password);

        Assert.True(service.VerifyPassword(user, password));
    }

    [Fact]
    public void PasswordService_ShouldRejectWrongPassword()
    {
        var service = new PasswordService();

        var user = new User
        {
            Username = "testuser"
        };

        user.PasswordHash = service.HashPassword(
            user,
            "StrongPass@123");

        Assert.False(
            service.VerifyPassword(user, "WrongPassword@123"));
    }
}
