using Microsoft.EntityFrameworkCore;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Data;

/// <summary>
/// EF Core Code First context: the C# model classes define the schema and migrations create it in SQL Server.
/// Constraints, the relationship and the seed data are configured here with the Fluent API.
/// </summary>
public class SchoolPortalDbContext(DbContextOptions<SchoolPortalDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<StudentRecord> StudentRecords => Set<StudentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Designation).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();      // the email is the login name
            entity.Property(x => x.Role).HasMaxLength(20).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<StudentRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.StudentName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Course).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Grade).HasPrecision(5, 2);

            // A teacher can create many records; deleting the teacher keeps the records.
            entity.HasOne(x => x.CreatedByTeacher)
                .WithMany()
                .HasForeignKey(x => x.CreatedByTeacherId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed data, inserted by the InitialCreate migration.
            entity.HasData(
                new StudentRecord
                {
                    Id = 1,
                    StudentName = "Aarav Kumar",
                    Email = "aarav@example.test",
                    Course = "Computer Science",
                    Grade = 88.50m,
                    CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new StudentRecord
                {
                    Id = 2,
                    StudentName = "Meera S",
                    Email = "meera@example.test",
                    Course = "Information Technology",
                    Grade = 92.00m,
                    CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                });
        });
    }
}
