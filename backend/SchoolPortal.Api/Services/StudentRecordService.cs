using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Repositories;

namespace SchoolPortal.Api.Services;

public class StudentRecordService(IStudentRecordRepository repository)
{
    public async Task<List<StudentRecordResponse>> GetAll() =>
        (await repository.GetAllAsync()).Select(Map).ToList();

    public async Task<StudentRecordResponse> Create(StudentRecordRequest request, int teacherId)
    {
        var record = new StudentRecord
        {
            StudentName = request.StudentName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Course = request.Course.Trim(),
            Grade = request.Grade,
            CreatedByTeacherId = teacherId
        };

        return Map(await repository.AddAsync(record));
    }

    public async Task<bool> Update(int id, StudentRecordRequest request)
    {
        var record = await repository.GetByIdAsync(id);

        if (record is null)
        {
            return false;
        }

        record.StudentName = request.StudentName.Trim();
        record.Email = request.Email.Trim().ToLowerInvariant();
        record.Course = request.Course.Trim();
        record.Grade = request.Grade;

        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var record = await repository.GetByIdAsync(id);

        if (record is null)
        {
            return false;
        }

        repository.Remove(record);
        await repository.SaveChangesAsync();
        return true;
    }

    private static StudentRecordResponse Map(StudentRecord record) =>
        new(record.Id, record.StudentName, record.Email, record.Course, record.Grade, record.CreatedAtUtc);
}
