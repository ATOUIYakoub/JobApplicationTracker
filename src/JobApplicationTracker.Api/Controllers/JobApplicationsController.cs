using JobApplicationTracker.Api.Dtos;
using JobApplicationTracker.Api.Models;
using JobApplicationTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace JobApplicationTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _service;

    public JobApplicationsController(IJobApplicationService service)
    {
        _service = service;
    }

    /// <summary>Get all job applications, optionally filtered by status.</summary>
    [HttpGet]
    public async Task<ActionResult<List<JobApplicationResponseDto>>> GetAll([FromQuery] ApplicationStatus? status)
    {
        return Ok(await _service.GetAllAsync(status));
    }

    /// <summary>Get a single job application by id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobApplicationResponseDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Create a new job application.</summary>
    [HttpPost]
    public async Task<ActionResult<JobApplicationResponseDto>> Create([FromBody] JobApplicationCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update the core details of a job application (does not change status).</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<JobApplicationResponseDto>> Update(int id, [FromBody] JobApplicationUpdateDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Move a job application to a new status in the pipeline.</summary>
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdateDto dto)
    {
        var (success, error) = await _service.UpdateStatusAsync(id, dto);
        if (!success)
        {
            return error == "Job application not found." ? NotFound(error) : BadRequest(error);
        }

        return NoContent();
    }

    /// <summary>Delete a job application.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    /// <summary>Get summary statistics across all job applications.</summary>
    [HttpGet("stats")]
    public async Task<ActionResult<ApplicationStatsDto>> GetStats()
    {
        return Ok(await _service.GetStatsAsync());
    }
}
