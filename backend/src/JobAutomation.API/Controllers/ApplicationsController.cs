using JobAutomation.Application.AI.Queries;
using JobAutomation.Application.Applications.Commands;
using JobAutomation.Application.Applications.Queries;
using JobAutomation.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobAutomation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ApplicationsController(ISender mediator) : ControllerBase
{
  private string UserId =>
      User.FindFirstValue(ClaimTypes.NameIdentifier)!;

  // GET /api/applications  — flat array matching frontend Application[]
  [HttpGet]
  public async Task<IActionResult> GetAll(CancellationToken ct)
  {
    var result = await mediator.Send(new GetApplicationsQuery(UserId), ct);
    return Ok(result);
  }

  // GET /api/applications/stats
  [HttpGet("stats")]
  public async Task<IActionResult> GetStats(CancellationToken ct)
  {
    var result = await mediator.Send(new GetApplicationStatsQuery(UserId), ct);
    return Ok(new
    {
      total = result.Total,
      saved = result.Saved,
      applied = result.Applied,
      skipped = result.Skipped,
      errors = result.Errors,
      appliedToday = result.AppliedToday,
    });
  }

  // POST /api/applications  — manually save a job (legacy / manual tracking)
  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateApplicationRequest req, CancellationToken ct)
  {
    var id = await mediator.Send(new CreateApplicationCommand(req.JobId, UserId, req.Notes), ct);
    return CreatedAtAction(nameof(GetAll), new { id }, new { id });
  }

  // PATCH /api/applications/{id}/status  — manual status update
  [HttpPatch("{id:guid}/status")]
  public async Task<IActionResult> UpdateStatus(
      Guid id, [FromBody] UpdateStatusRequest req, CancellationToken ct)
  {
    await mediator.Send(new UpdateApplicationStatusCommand(id, UserId, req.Status, req.Notes), ct);
    return NoContent();
  }

  // DELETE /api/applications/{id}  — remove an application record
  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
  {
    await mediator.Send(new DeleteApplicationCommand(id, UserId), ct);
    return NoContent();
  }

  // GET /api/applications/{id}/cover-letter  — AI cover letter
  [HttpGet("{id:guid}/cover-letter")]
  public async Task<IActionResult> GenerateCoverLetter(Guid id, CancellationToken ct)
  {
    var result = await mediator.Send(new GenerateCoverLetterQuery(ApplicationId: id, UserId: UserId), ct);
    return Ok(new { coverLetter = result });
  }
}

public record CreateApplicationRequest(Guid JobId, string? Notes);
public record UpdateStatusRequest(ApplicationStatus Status, string? Notes);
