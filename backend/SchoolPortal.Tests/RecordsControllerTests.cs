using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolPortal.Api.Controllers;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Repositories;
using SchoolPortal.Api.Services;
using Xunit;

namespace SchoolPortal.Tests;

/// <summary>
/// Controller tests: the real service runs on top of a mocked repository, so HTTP results,
/// the JWT teacher id and exception handling are all checked without a database.
/// </summary>
public class RecordsControllerTests
{
    private readonly Mock<IStudentRecordRepository> repository = new();

    private RecordsController CreateController(string? userId = "7")
    {
        var controller = new RecordsController(new StudentRecordService(repository.Object), Mock.Of<ILogger<RecordsController>>());

        var claims = new List<Claim> { new(ClaimTypes.Role, "Teacher") };
        if (userId != null)
        {
            claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));
        }

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")) }
        };

        return controller;
    }

    private static StudentRecordRequest ValidRequest() => new("Ananya Rao", "ananya@example.com", "Mathematics", 91.5m);

    // ---------------- READ ----------------

    [Fact]
    public async Task Get_ReturnsOkWithTheRecords()
    {
        repository.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<StudentRecord> { new() { Id = 1, StudentName = "Asha" } });

        var result = await CreateController().Get();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Single((List<StudentRecordResponse>)ok.Value!);
    }

    [Fact]
    public async Task Get_Returns500_WhenTheDatabaseFails()
    {
        repository.Setup(x => x.GetAllAsync()).ThrowsAsync(new InvalidOperationException("database unavailable"));

        var result = await CreateController().Get();

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    // ---------------- CREATE ----------------

    [Fact]
    public async Task Create_ReturnsCreated_AndStoresTheTeacherIdFromTheToken()
    {
        StudentRecord? saved = null;
        repository.Setup(x => x.AddAsync(It.IsAny<StudentRecord>()))
            .Callback<StudentRecord>(r => saved = r)
            .ReturnsAsync((StudentRecord r) => { r.Id = 5; return r; });

        var result = await CreateController(userId: "42").Create(ValidRequest());

        var created = Assert.IsType<CreatedResult>(result);
        Assert.Equal("/api/records/5", created.Location);
        Assert.Equal(42, saved!.CreatedByTeacherId);
    }

    [Fact]
    public async Task Create_ReturnsUnauthorized_WhenTheTokenHasNoUserId()
    {
        var result = await CreateController(userId: null).Create(ValidRequest());

        Assert.IsType<UnauthorizedObjectResult>(result);
        repository.Verify(x => x.AddAsync(It.IsAny<StudentRecord>()), Times.Never);
    }

    [Fact]
    public async Task Create_Returns500_WhenTheDatabaseSaveFails()
    {
        repository.Setup(x => x.AddAsync(It.IsAny<StudentRecord>())).ThrowsAsync(new DbUpdateException("insert failed"));

        var result = await CreateController().Create(ValidRequest());

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    // ---------------- UPDATE ----------------

    [Fact]
    public async Task Update_ReturnsNoContent_ForAnExistingRecord()
    {
        repository.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(new StudentRecord { Id = 3 });
        repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        Assert.IsType<NoContentResult>(await CreateController().Update(3, ValidRequest()));
    }

    [Fact]
    public async Task Update_ReturnsNotFound_ForAnUnknownRecord()
    {
        repository.Setup(x => x.GetByIdAsync(3)).ReturnsAsync((StudentRecord?)null);

        Assert.IsType<NotFoundObjectResult>(await CreateController().Update(3, ValidRequest()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public async Task Update_ReturnsBadRequest_ForANonPositiveId(int id)
    {
        Assert.IsType<BadRequestObjectResult>(await CreateController().Update(id, ValidRequest()));
        repository.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    // ---------------- DELETE ----------------

    [Fact]
    public async Task Delete_ReturnsNoContent_ForAnExistingRecord()
    {
        var record = new StudentRecord { Id = 8 };
        repository.Setup(x => x.GetByIdAsync(8)).ReturnsAsync(record);
        repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        Assert.IsType<NoContentResult>(await CreateController().Delete(8));
        repository.Verify(x => x.Remove(record), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_ForAnUnknownRecord()
    {
        repository.Setup(x => x.GetByIdAsync(8)).ReturnsAsync((StudentRecord?)null);

        Assert.IsType<NotFoundObjectResult>(await CreateController().Delete(8));
    }

    [Fact]
    public async Task Delete_ReturnsBadRequest_ForANonPositiveId()
    {
        Assert.IsType<BadRequestObjectResult>(await CreateController().Delete(0));
    }

    [Fact]
    public async Task Delete_Returns500_WhenTheDatabaseFails()
    {
        repository.Setup(x => x.GetByIdAsync(8)).ReturnsAsync(new StudentRecord { Id = 8 });
        repository.Setup(x => x.SaveChangesAsync()).ThrowsAsync(new DbUpdateException("delete failed"));

        Assert.Equal(500, Assert.IsType<ObjectResult>(await CreateController().Delete(8)).StatusCode);
    }
}
