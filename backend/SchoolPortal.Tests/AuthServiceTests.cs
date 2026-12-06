using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SchoolPortal.Api.Data;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Services;
using Xunit;

namespace SchoolPortal.Tests;

/// <summary>Registration and login. These run against EF Core's in-memory provider, so no SQL Server is needed.</summary>
public class AuthServiceTests
{
    private static (SchoolPortalDbContext Db, AuthService Service) Setup()
    {
        var options = new DbContextOptionsBuilder<SchoolPortalDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new SchoolPortalDbContext(options);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Jwt:Key", "TEST_ONLY_SECRET_KEY_32_CHARACTERS_MINIMUM" },
                { "Jwt:Issuer", "Test" },
                { "Jwt:Audience", "Test" },
                { "Jwt:ExpiresMinutes", "60" }
            })
            .Build();

        return (db, new AuthService(db, new TokenService(config)));
    }

    private static RegisterRequest Registration(string designation, DateOnly dateOfBirth, string email = "user@test.com") =>
        new("Test User", dateOfBirth, designation, email, "Password123!");

    // ---------------- valid input ----------------

    [Fact]
    public async Task Register_StoresHashedPassword_AndReturnsToken()
    {
        var (db, service) = Setup();

        var result = await service.Register(Registration("Teacher", new DateOnly(1990, 1, 1), "teacher@test.com"));

        Assert.NotNull(result);
        var saved = await db.Users.SingleAsync();
        Assert.NotEqual("Password123!", saved.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("Password123!", saved.PasswordHash));
    }

    [Fact]
    public async Task Register_DesignationDecidesTheRole()
    {
        var (_, service) = Setup();

        var teacher = await service.Register(Registration("Teacher", new DateOnly(1990, 1, 1), "t@test.com"));
        var student = await service.Register(Registration("student", new DateOnly(2000, 1, 1), "s@test.com"));

        Assert.Equal("Teacher", teacher!.Role);
        Assert.Equal("Student", student!.Role);       // case-insensitive input is normalised
    }

    [Fact]
    public async Task Register_NormalisesTheEmail()
    {
        var (db, service) = Setup();

        await service.Register(Registration("Student", new DateOnly(2000, 1, 1), "  Mixed.Case@Test.COM "));

        Assert.Equal("mixed.case@test.com", (await db.Users.SingleAsync()).Email);
    }

    [Fact]
    public async Task Login_ReturnsATokenWithTheRoleClaim_ForValidCredentials()
    {
        var (_, service) = Setup();
        await service.Register(Registration("Teacher", new DateOnly(1990, 1, 1), "login@test.com"));

        var result = await service.Login(new LoginRequest("LOGIN@test.com", "Password123!"));

        Assert.NotNull(result);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result!.Token);
        Assert.Contains(jwt.Claims, c => (c.Type == ClaimTypes.Role || c.Type == "role") && c.Value == "Teacher");
    }

    // ---------------- edge cases / invalid input ----------------

    [Fact]
    public async Task Register_RejectsADuplicateEmail()
    {
        var (_, service) = Setup();
        var request = Registration("Student", new DateOnly(2000, 1, 1), "same@test.com");

        Assert.NotNull(await service.Register(request));
        Assert.Null(await service.Register(request));
    }

    [Fact]
    public async Task Register_RejectsATeacherYoungerThan18()
    {
        var (_, service) = Setup();
        var sixteen = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));

        await Assert.ThrowsAsync<ArgumentException>(() => service.Register(Registration("Teacher", sixteen)));
    }

    [Fact]
    public async Task Register_AllowsAStudentYoungerThan18()
    {
        var (_, service) = Setup();
        var sixteen = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));

        Assert.NotNull(await service.Register(Registration("Student", sixteen)));
    }

    [Fact]
    public async Task Register_RejectsADateOfBirthInTheFuture()
    {
        var (_, service) = Setup();
        var tomorrow = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

        await Assert.ThrowsAsync<ArgumentException>(() => service.Register(Registration("Student", tomorrow)));
    }

    [Theory]
    [InlineData("Admin")]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Register_RejectsAnInvalidDesignation(string designation)
    {
        var (_, service) = Setup();

        await Assert.ThrowsAsync<ArgumentException>(() => service.Register(Registration(designation, new DateOnly(1990, 1, 1))));
    }

    [Fact]
    public async Task Login_ReturnsNull_ForAWrongPassword()
    {
        var (_, service) = Setup();
        await service.Register(Registration("Student", new DateOnly(2000, 1, 1), "pw@test.com"));

        Assert.Null(await service.Login(new LoginRequest("pw@test.com", "WrongPassword")));
    }

    [Fact]
    public async Task Login_ReturnsNull_ForAnUnknownUser()
    {
        var (_, service) = Setup();

        Assert.Null(await service.Login(new LoginRequest("nobody@test.com", "wrong")));
    }
}
