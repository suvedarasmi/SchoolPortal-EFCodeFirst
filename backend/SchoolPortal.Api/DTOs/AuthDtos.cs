using System.ComponentModel.DataAnnotations;

namespace SchoolPortal.Api.DTOs;

/// <summary>Registration form: Name, Date of Birth, Designation (Student or Teacher), Email and Password.</summary>
public record RegisterRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required] DateOnly DateOfBirth,
    [Required, RegularExpression("^(Student|Teacher)$", ErrorMessage = "Designation must be Student or Teacher.")] string Designation,
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record AuthResponse(string Token, string Name, string Email, string Role, DateTime ExpiresAtUtc);

public record StudentRecordRequest(
    [Required, StringLength(100, MinimumLength = 2)] string StudentName,
    [Required, EmailAddress] string Email,
    [Required, StringLength(100)] string Course,
    [Range(0, 100)] decimal Grade);

public record StudentRecordResponse(int Id, string StudentName, string Email, string Course, decimal Grade, DateTime CreatedAtUtc);
