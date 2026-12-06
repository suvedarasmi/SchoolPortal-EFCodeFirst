namespace SchoolPortal.Api.Models;

/// <summary>A student record. Only Teachers create, update and delete these.</summary>
public class StudentRecord
{
    public int Id { get; set; }

    public string StudentName { get; set; } = "";

    public string Email { get; set; } = "";

    public string Course { get; set; } = "";

    public decimal Grade { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public int? CreatedByTeacherId { get; set; }

    public User? CreatedByTeacher { get; set; }
}
