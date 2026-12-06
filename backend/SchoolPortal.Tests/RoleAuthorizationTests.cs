using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SchoolPortal.Api.Controllers;
using Xunit;

namespace SchoolPortal.Tests;

/// <summary>
/// Role-based access: Students can only read, Teachers can perform all CRUD operations.
/// ASP.NET Core enforces these [Authorize] attributes (401 when not signed in, 403 for the wrong role),
/// so checking them proves "Students cannot perform CRUD, Teachers can".
/// </summary>
public class RoleAuthorizationTests
{
    private static AuthorizeAttribute? MethodAuthorize(string method) =>
        typeof(RecordsController).GetMethod(method)!.GetCustomAttribute<AuthorizeAttribute>();

    [Fact]
    public void RecordsController_RequiresALogin()
    {
        Assert.NotNull(typeof(RecordsController).GetCustomAttribute<AuthorizeAttribute>());
    }

    [Theory]
    [InlineData(nameof(RecordsController.Create))]
    [InlineData(nameof(RecordsController.Update))]
    [InlineData(nameof(RecordsController.Delete))]
    public void WriteOperations_AreRestrictedToTeachers(string method)
    {
        var attribute = MethodAuthorize(method);

        Assert.NotNull(attribute);
        Assert.Equal("Teacher", attribute!.Roles);
    }

    [Fact]
    public void ReadOperation_IsOpenToStudentsAndTeachers()
    {
        // No extra role restriction on Get, so any signed-in user (Student or Teacher) can read.
        Assert.Null(MethodAuthorize(nameof(RecordsController.Get)));
    }

    [Fact]
    public void AuthController_IsNotProtected_SoUsersCanRegisterAndSignIn()
    {
        Assert.Null(typeof(AuthController).GetCustomAttribute<AuthorizeAttribute>());
    }
}
