using Microsoft.EntityFrameworkCore;
using SchoolPortal.Api.Data;
using SchoolPortal.Api.Models;
namespace SchoolPortal.Api.Repositories;
public sealed class StudentRecordRepository(SchoolPortalDbContext db) : IStudentRecordRepository
{
    public async Task<IReadOnlyList<StudentRecord>> GetAllAsync() => await db.StudentRecords.AsNoTracking().OrderBy(x => x.StudentName).ToListAsync();
    public async Task<StudentRecord> AddAsync(StudentRecord record) { db.StudentRecords.Add(record); await db.SaveChangesAsync(); return record; }
    public Task<StudentRecord?> GetByIdAsync(int id) => db.StudentRecords.FindAsync(id).AsTask();
    public Task SaveChangesAsync() => db.SaveChangesAsync();
    public void Remove(StudentRecord record) => db.StudentRecords.Remove(record);
}
