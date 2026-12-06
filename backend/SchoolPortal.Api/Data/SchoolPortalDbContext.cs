using Microsoft.EntityFrameworkCore;
using SchoolPortal.Api.Models;
namespace SchoolPortal.Api.Data;
public class SchoolPortalDbContext(DbContextOptions<SchoolPortalDbContext> options) : DbContext(options) {
 public DbSet<User> Users => Set<User>(); public DbSet<StudentRecord> StudentRecords => Set<StudentRecord>();
 protected override void OnModelCreating(ModelBuilder b) {
  b.Entity<User>(e => { e.HasKey(x=>x.Id); e.Property(x=>x.Name).HasMaxLength(100).IsRequired(); e.Property(x=>x.Designation).HasMaxLength(100).IsRequired(); e.Property(x=>x.Email).HasMaxLength(256).IsRequired(); e.HasIndex(x=>x.Email).IsUnique(); e.Property(x=>x.Role).HasMaxLength(20).IsRequired(); e.Property(x=>x.PasswordHash).IsRequired(); });
  b.Entity<StudentRecord>().HasData(new StudentRecord { Id=1, StudentName="Aarav Kumar", Email="aarav@example.test", Course="Computer Science", Grade=88.50m, CreatedAtUtc=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) }, new StudentRecord { Id=2, StudentName="Meera S", Email="meera@example.test", Course="Information Technology", Grade=92.00m, CreatedAtUtc=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) });
  b.Entity<StudentRecord>(e => { e.HasKey(x=>x.Id); e.Property(x=>x.StudentName).HasMaxLength(100).IsRequired(); e.Property(x=>x.Email).HasMaxLength(256).IsRequired(); e.Property(x=>x.Course).HasMaxLength(100).IsRequired(); e.Property(x=>x.Grade).HasPrecision(5,2); e.HasOne(x=>x.CreatedByTeacher).WithMany().HasForeignKey(x=>x.CreatedByTeacherId).OnDelete(DeleteBehavior.SetNull); });
 }
}
