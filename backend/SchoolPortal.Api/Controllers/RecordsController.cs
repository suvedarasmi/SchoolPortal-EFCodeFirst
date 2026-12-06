using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Api.Controllers;

/// <summary>
/// Student records. Students and Teachers can read; only Teachers can create, update or delete.
/// The role comes from the JWT, so the rule is enforced on the server and not only hidden in the UI.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecordsController(StudentRecordService records, ILogger<RecordsController> log) : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> Get() =>
        ExecuteAsync(async () => Ok(await records.GetAll()), "Unable to load the records.");

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public Task<IActionResult> Create(StudentRecordRequest request)
    {
        if (!int.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var teacherId))
        {
            return Task.FromResult<IActionResult>(Unauthorized(new { message = "The signed-in user could not be identified." }));
        }

        return ExecuteAsync(async () =>
        {
            var created = await records.Create(request, teacherId);
            return Created($"/api/records/{created.Id}", created);
        }, "Unable to create the record.");
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public Task<IActionResult> Update(int id, StudentRecordRequest request)
    {
        if (id <= 0)
        {
            return Task.FromResult<IActionResult>(BadRequest(new { message = "ID must be positive." }));
        }

        return ExecuteAsync(async () =>
        {
            if (!await records.Update(id, request))
            {
                return NotFound(new { message = "Record not found." });
            }

            return NoContent();
        }, "Unable to update the record.");
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return Task.FromResult<IActionResult>(BadRequest(new { message = "ID must be positive." }));
        }

        return ExecuteAsync(async () =>
        {
            if (!await records.Delete(id))
            {
                return NotFound(new { message = "Record not found." });
            }

            return NoContent();
        }, "Unable to delete the record.");
    }

    /// <summary>Runs an action; any database failure becomes a clean HTTP 500 instead of an unhandled exception.</summary>
    private async Task<IActionResult> ExecuteAsync(Func<Task<IActionResult>> action, string failureMessage)
    {
        try
        {
            return await action();
        }
        catch (Exception ex)
        {
            log.LogError(ex, "{Message}", failureMessage);
            return StatusCode(500, new { message = failureMessage });
        }
    }
}
