using Moq;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Repositories;
using SchoolPortal.Api.Services;
using Xunit;
namespace SchoolPortal.Tests;
public class StudentRecordServiceTests
{
    private readonly Mock<IStudentRecordRepository> repository = new(MockBehavior.Strict);
    private StudentRecordService CreateService() => new(repository.Object);
    private static StudentRecordRequest ValidRequest() => new("  Ananya Rao  "," ANANYA@EXAMPLE.COM "," Mathematics ",91.5m);

    [Fact] public async Task GetAll_ReturnsMappedRecords()
    {
        repository.Setup(x=>x.GetAllAsync()).ReturnsAsync(new List<StudentRecord>{new(){Id=4,StudentName="Ananya",Email="a@test.com",Course="Math",Grade=91}});
        var result=await CreateService().GetAll();
        Assert.Single(result); Assert.Equal("Ananya",result[0].StudentName); repository.VerifyAll();
    }
    [Fact] public async Task Create_TrimsAndNormalizesValues_AndStoresTeacherId()
    {
        repository.Setup(x=>x.AddAsync(It.Is<StudentRecord>(r=>r.StudentName=="Ananya Rao" && r.Email=="ananya@example.com" && r.Course=="Mathematics" && r.CreatedByTeacherId==7)))
            .ReturnsAsync((StudentRecord r)=>{r.Id=12;return r;});
        var result=await CreateService().Create(ValidRequest(),7);
        Assert.Equal(12,result.Id); Assert.Equal("ananya@example.com",result.Email); repository.VerifyAll();
    }
    [Fact] public async Task Update_ReturnsFalse_WhenRecordDoesNotExist()
    {
        repository.Setup(x=>x.GetByIdAsync(99)).ReturnsAsync((StudentRecord?)null);
        Assert.False(await CreateService().Update(99,ValidRequest())); repository.VerifyAll();
        repository.Verify(x=>x.SaveChangesAsync(),Times.Never);
    }
    [Fact] public async Task Update_ChangesRecordAndSaves()
    {
        var record=new StudentRecord{Id=2,StudentName="Old",Email="old@test.com",Course="Old Course",Grade=50};
        repository.Setup(x=>x.GetByIdAsync(2)).ReturnsAsync(record); repository.Setup(x=>x.SaveChangesAsync()).Returns(Task.CompletedTask);
        Assert.True(await CreateService().Update(2,ValidRequest())); Assert.Equal("Ananya Rao",record.StudentName); Assert.Equal("ananya@example.com",record.Email); repository.VerifyAll();
    }
    [Fact] public async Task Delete_RemovesExistingRecord()
    {
        var record=new StudentRecord{Id=3}; repository.Setup(x=>x.GetByIdAsync(3)).ReturnsAsync(record); repository.Setup(x=>x.Remove(record)); repository.Setup(x=>x.SaveChangesAsync()).Returns(Task.CompletedTask);
        Assert.True(await CreateService().Delete(3)); repository.VerifyAll();
    }
}
