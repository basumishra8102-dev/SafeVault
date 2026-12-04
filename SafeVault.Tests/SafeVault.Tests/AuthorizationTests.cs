using Microsoft.AspNetCore.Authorization;
using SafeVault.Controllers;
using Xunit;

namespace SafeVault.Tests;

public class AuthorizationTests
{
    [Fact]
    public void AdminController_ShouldRequireAuthorization()
    {
        var attributes = typeof(AdminController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), true);

        Assert.NotEmpty(attributes);
    }

    [Fact]
    public void AdminController_ShouldAllowOnlyAdminRole()
    {
        var attribute = typeof(AdminController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .FirstOrDefault();

        Assert.NotNull(attribute);
        Assert.Equal("Admin", attribute!.Roles);
    }
}
