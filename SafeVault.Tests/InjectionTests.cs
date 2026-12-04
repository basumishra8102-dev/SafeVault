using System.ComponentModel.DataAnnotations;
using SafeVault.Models;
using Xunit;

namespace SafeVault.Tests;

public class InjectionTests
{
    private static bool IsValid(RegisterRequest request)
    {
        var context = new ValidationContext(request);
        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            request,
            context,
            results,
            validateAllProperties: true);
    }

    [Fact]
    public void Registration_ShouldRejectSqlInjectionLikeUsername()
    {
        var request = new RegisterRequest
        {
            Username = "' OR 1=1 --",
            Email = "test@example.com",
            Password = "StrongPass@123"
        };

        Assert.False(IsValid(request));
    }

    [Fact]
    public void Registration_ShouldRejectHtmlScriptUsername()
    {
        var request = new RegisterRequest
        {
            Username = "<script>alert(1)</script>",
            Email = "test@example.com",
            Password = "StrongPass@123"
        };

        Assert.False(IsValid(request));
    }

    [Fact]
    public void Registration_ShouldAcceptValidUsername()
    {
        var request = new RegisterRequest
        {
            Username = "Basu_123",
            Email = "test@example.com",
            Password = "StrongPass@123"
        };

        Assert.True(IsValid(request));
    }
}
