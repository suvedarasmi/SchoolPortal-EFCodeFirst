namespace SchoolPortal.Api.Models;

/// <summary>A login account. Designation is "Student" or "Teacher"; Role mirrors it and is the value stored in the JWT.</summary>
public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public DateOnly DateOfBirth { get; set; }

    public string Designation { get; set; } = "";

    public string Email { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = "Student";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
