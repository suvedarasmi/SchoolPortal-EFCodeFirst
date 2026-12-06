using Microsoft.EntityFrameworkCore;
using Moq;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Repositories;
using SchoolPortal.Api.Services;
using Xunit;

namespace SchoolPortal.Tests;

/// <summary>CRUD tests for StudentRecordService. The repository is mocked with Moq (strict), so no test touches a database.</summary>
public class StudentRecordServiceTests
{
    private readonly Mock<IStudentRecordRepository> repository = new(MockBehavior.Strict);

    private StudentRecordService CreateService() => new(repository.Object);

    private static StudentRecordRequest ValidRequest() => new("  Ananya Rao  ", " ANANYA@EXAMPLE.COM ", " Mathematics ", 91.5m);

    // ---------------- READ ----------------

    [Fact]
    public async Task GetAll_ReturnsMappedRecords()
    {
        // Arrange
        repository.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<StudentRecord>
        {
            new() { Id = 4, StudentName = "Ananya", Email = "a@test.com", Course = "Math", Grade = 91 }
        });

        // Act
        var result = await CreateService().GetAll();

        // Assert
        Assert.Single(result);
        Assert.Equal("Ananya", result[0].StudentName);
        repository.VerifyAll();
    }

    [Fact]
    public async Task GetAll_ReturnsAnEmptyList_WhenThereAreNoRecords()
    {
        repository.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<StudentRecord>());

        Assert.Empty(await CreateService().GetAll());
    }

    // ---------------- CREATE ----------------

    [Fact]
    public async Task Create_TrimsAndNormalizesValues_AndStoresTeacherId()
    {
        repository
            .Setup(x => x.AddAsync(It.Is<StudentRecord>(r =>
                r.StudentName == "Ananya Rao" &&
                r.Email == "ananya@example.com" &&
                r.Course == "Mathematics" &&
                r.CreatedByTeacherId == 7)))
            .ReturnsAsync((StudentRecord r) => { r.Id = 12; return r; });

        var result = await CreateService().Create(ValidRequest(), 7);

        Assert.Equal(12, result.Id);
        Assert.Equal("ananya@example.com", result.Email);
        repository.VerifyAll();
    }

    // ---------------- UPDATE ----------------

    [Fact]
    public async Task Update_ReturnsFalse_WhenRecordDoesNotExist()
    {
        repository.Setup(x => x.GetByIdAsync(99)).ReturnsAsync((StudentRecord?)null);

        Assert.False(await CreateService().Update(99, ValidRequest()));

        repository.VerifyAll();
        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Update_ChangesRecordAndSaves()
    {
        var record = new StudentRecord { Id = 2, StudentName = "Old", Email = "old@test.com", Course = "Old Course", Grade = 50 };
        repository.Setup(x => x.GetByIdAsync(2)).ReturnsAsync(record);
        repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        Assert.True(await CreateService().Update(2, ValidRequest()));

        Assert.Equal("Ananya Rao", record.StudentName);
        Assert.Equal("ananya@example.com", record.Email);
        repository.VerifyAll();
    }

    // ---------------- DELETE ----------------

    [Fact]
    public async Task Delete_RemovesExistingRecord()
    {
        var record = new StudentRecord { Id = 3 };
        repository.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(record);
        repository.Setup(x => x.Remove(record));
        repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        Assert.True(await CreateService().Delete(3));

        repository.VerifyAll();
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenRecordDoesNotExist()
    {
        repository.Setup(x => x.GetByIdAsync(404)).ReturnsAsync((StudentRecord?)null);

        Assert.False(await CreateService().Delete(404));

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    // ---------------- exceptions from the data layer ----------------

    [Fact]
    public async Task Create_PropagatesADatabaseFailure_SoTheControllerCanHandleIt()
    {
        repository.Setup(x => x.AddAsync(It.IsAny<StudentRecord>())).ThrowsAsync(new DbUpdateException("insert failed"));

        await Assert.ThrowsAsync<DbUpdateException>(() => CreateService().Create(ValidRequest(), 1));
    }
}
