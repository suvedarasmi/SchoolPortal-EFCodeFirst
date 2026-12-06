using SchoolPortal.Api.Models;
namespace SchoolPortal.Api.Repositories;
public interface IStudentRecordRepository
{
    Task<IReadOnlyList<StudentRecord>> GetAllAsync();
    Task<StudentRecord> AddAsync(StudentRecord record);
    Task<StudentRecord?> GetByIdAsync(int id);
    Task SaveChangesAsync();
    void Remove(StudentRecord record);
}
