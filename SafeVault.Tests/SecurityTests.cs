
using System.ComponentModel.DataAnnotations;
using SafeVault.Models;
using SafeVault.Services;
using Xunit;

namespace SafeVault.Tests;

public class SecurityTests
{
    [Fact]
    public void PasswordHash_ShouldVerifyCorrectPassword()
    {
        var service = new PasswordService();

        var user = new User
        {
            Username = "testuser",
            Email = "test@example.com",
            Role = "User"
        };

        user.PasswordHash = service.HashPassword(
            user, "StrongPassword123!");

        Assert.True(
            service.VerifyPassword(user, "StrongPassword123!"));

        Assert.False(
            service.VerifyPassword(user, "WrongPassword123!"));
    }

    [Fact]
    public void Registration_ShouldRejectInvalidUsername()
    {
        var request = new RegisterRequest
        {
            Username = "bad user!",
            Email = "test@example.com",
            Password = "StrongPassword123!"
        };

        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);

        bool isValid = Validator.TryValidateObject(
            request,
            context,
            results,
            validateAllProperties: true);

        Assert.False(isValid);
    }

    [Fact]
    public void Registration_ShouldAcceptValidUserData()
    {
        var request = new RegisterRequest
        {
            Username = "test_user",
            Email = "test@example.com",
            Password = "StrongPassword123!"
        };

        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);

        bool isValid = Validator.TryValidateObject(
            request,
            context,
            results,
            validateAllProperties: true);

        Assert.True(isValid);
    }
}
