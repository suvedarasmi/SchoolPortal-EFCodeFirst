using Microsoft.EntityFrameworkCore;
using SchoolPortal.Api.Data;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Services;

public class AuthService(SchoolPortalDbContext db, TokenService tokens)
{
    private const int MinimumTeacherAge = 18;

    /// <summary>Creates an account. Returns null when the email is already registered; throws ArgumentException for invalid input.</summary>
    public async Task<AuthResponse?> Register(RegisterRequest request)
    {
        var designation = NormalizeDesignation(request.Designation);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (request.DateOfBirth > today)
        {
            throw new ArgumentException("Date of birth cannot be in the future.");
        }

        if (designation == "Teacher" && request.DateOfBirth > today.AddYears(-MinimumTeacherAge))
        {
            throw new ArgumentException("Teachers must be at least 18 years old.");
        }

        var email = request.Email.Trim().ToLowerInvariant();

        if (await db.Users.AnyAsync(existing => existing.Email == email))
        {
            return null;
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            DateOfBirth = request.DateOfBirth,
            Designation = designation,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = designation          // the designation decides the role: Student = read, Teacher = CRUD
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return CreateResponse(user);
    }

    /// <summary>Returns a token for valid credentials, otherwise null.</summary>
    public async Task<AuthResponse?> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(User user)
    {
        var (token, expires) = tokens.Create(user);
        return new AuthResponse(token, user.Name, user.Email, user.Role, expires);
    }

    private static string NormalizeDesignation(string? designation)
    {
        if (string.Equals(designation?.Trim(), "Teacher", StringComparison.OrdinalIgnoreCase))
        {
            return "Teacher";
        }

        if (string.Equals(designation?.Trim(), "Student", StringComparison.OrdinalIgnoreCase))
        {
            return "Student";
        }

        throw new ArgumentException("Designation must be Student or Teacher.");
    }
}
