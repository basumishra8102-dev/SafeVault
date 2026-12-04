
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SafeVault.Controllers;
using Xunit;

namespace SafeVault.Tests;

public class AuthorizationTests
{
    [Fact]
    public void AdminController_ShouldRequireAdminRole()
    {
        var attribute = typeof(AdminController)
            .GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("Admin", attribute!.Roles);
    }

    [Fact]
    public void AdminController_ShouldRequireAuthentication()
    {
        var attribute = typeof(AdminController)
            .GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attribute);
        Assert.False(string.IsNullOrWhiteSpace(attribute!.Roles));
    }
}
