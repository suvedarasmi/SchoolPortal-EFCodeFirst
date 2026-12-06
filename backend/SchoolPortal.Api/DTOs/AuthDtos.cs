using System.ComponentModel.DataAnnotations;
namespace SchoolPortal.Api.DTOs;
public record RegisterRequest([Required, StringLength(100,MinimumLength=2)] string Name, [Required] DateOnly DateOfBirth, [Required, StringLength(100)] string Designation, [Required,EmailAddress] string Email, [Required,MinLength(8)] string Password, [Required,RegularExpression("^(Student|Teacher)$")] string Role);
public record LoginRequest([Required,EmailAddress] string Email, [Required] string Password);
public record AuthResponse(string Token, string Name, string Email, string Role, DateTime ExpiresAtUtc);
public record StudentRecordRequest([Required, StringLength(100,MinimumLength=2)] string StudentName, [Required,EmailAddress] string Email, [Required,StringLength(100)] string Course, [Range(0,100)] decimal Grade);
public record StudentRecordResponse(int Id,string StudentName,string Email,string Course,decimal Grade,DateTime CreatedAtUtc);
