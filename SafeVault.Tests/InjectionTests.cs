
using SafeVault.Models;
using Xunit;

namespace SafeVault.Tests;

public class InjectionTests
{
    [Theory]
    [InlineData("' OR '1'='1")]
    [InlineData("admin'--")]
    [InlineData("' UNION SELECT * FROM Users--")]
    public void UsernameValidation_ShouldRejectSqlInjectionPayloads(
        string maliciousInput)
    {
        var user = new User
        {
            Username = maliciousInput,
            Email = "test@example.com",
            PasswordHash = "test-hash",
            Role = "User"
        };

        var context = new System.ComponentModel.DataAnnotations
            .ValidationContext(user);

        var results = new List<System.ComponentModel.DataAnnotations
            .ValidationResult>();

        bool isValid =
            System.ComponentModel.DataAnnotations.Validator
            .TryValidateObject(user, context, results, true);

        Assert.False(isValid);
    }

    [Theory]
    [InlineData("<script>alert('XSS')</script>")]
    [InlineData("<img src=x onerror=alert(1)>")]
    [InlineData("<iframe src='javascript:alert(1)'></iframe>")]
    public void UsernameValidation_ShouldRejectHtmlInjectionPayloads(
        string maliciousInput)
    {
        var user = new User
        {
            Username = maliciousInput,
            Email = "test@example.com",
            PasswordHash = "test-hash",
            Role = "User"
        };

        var context = new System.ComponentModel.DataAnnotations
            .ValidationContext(user);

        var results = new List<System.ComponentModel.DataAnnotations
            .ValidationResult>();

        bool isValid =
            System.ComponentModel.DataAnnotations.Validator
            .TryValidateObject(user, context, results, true);

        Assert.False(isValid);
    }
}
