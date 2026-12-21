using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using JobAutomation.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobAutomation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ApplyController(
    IAppDbContext db,
    IAutomationService automation) : ControllerBase
{
  private string UserId =>
      User.FindFirstValue(ClaimTypes.NameIdentifier)!;

  // POST /api/apply/{id}
  [HttpPost("{id:guid}")]
  public async Task<IActionResult> ApplyOne(Guid id, CancellationToken ct)
  {
    var job = await db.Jobs.FindAsync(new object[] { id }, ct);
    if (job is null) return NotFound();

    var profile = await GetUserProfile(ct);
    var result = await automation.ApplyToJobAsync(job, profile, ct);

    // Use CancellationToken.None — the automation takes 30-60 s and the HTTP client
    // may have timed out by now; we must always persist the result.
    await RecordApplication(job, result.Status, CancellationToken.None);

    return Ok(result);
  }

  // POST /api/apply/batch
  [HttpPost("batch")]
  public async Task<IActionResult> ApplyBatch([FromBody] BatchApplyRequest req, CancellationToken ct)
  {
    var results = new List<ApplyResult>();
    var profile = await GetUserProfile(ct);

    foreach (var idStr in req.JobIds)
    {
      if (!Guid.TryParse(idStr, out var id)) continue;

      var job = await db.Jobs.FindAsync(new object[] { id }, ct);
      if (job is null)
      {
        results.Add(new ApplyResult(idStr, "error", "Job not found."));
        continue;
      }

      var result = await automation.ApplyToJobAsync(job, profile, ct);
      await RecordApplication(job, result.Status, CancellationToken.None);
      results.Add(result);
    }

    return Ok(results);
  }

  // ── Helpers ───────────────────────────────────────────────────────────────

  private async Task<UserProfile> GetUserProfile(CancellationToken ct)
  {
    var settings = await db.UserSettings
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.UserId == UserId, ct);

    return settings is null
        ? new UserProfile(null, null, null, null, null, null, false, UserId)
        : new UserProfile(
            settings.Name,
            settings.Email,
            settings.Phone,
            settings.YearsOfExperience,
            settings.DesiredSalary,
            settings.WorkAuthorization,
            settings.WillingToRelocate,
            UserId);
  }

  private async Task RecordApplication(Job job, string status, CancellationToken ct)
  {
    var enumStatus = status switch
    {
      "applied" => ApplicationStatus.Applied,
      "skipped" => ApplicationStatus.Skipped,
      _ => ApplicationStatus.Error,
    };

    // Mark job as applied so the search page reflects the correct status
    if (enumStatus == ApplicationStatus.Applied && !job.IsApplied)
    {
      var trackedJob = await db.Jobs.FindAsync(new object[] { job.Id }, ct);
      if (trackedJob is not null)
        trackedJob.IsApplied = true;
    }

    // Upsert: one record per job per user
    var existing = await db.JobApplications
        .FirstOrDefaultAsync(a => a.JobId == job.Id && a.UserId == UserId, ct);

    if (existing is not null)
    {
      existing.Status = enumStatus;
      if (enumStatus == ApplicationStatus.Applied)
        existing.AppliedAt = DateTime.UtcNow;
    }
    else
    {
      db.JobApplications.Add(new JobApplication
      {
        JobId  = job.Id,
        UserId = UserId,
        Status = enumStatus,
        AppliedAt = enumStatus == ApplicationStatus.Applied ? DateTime.UtcNow : null,
      });
    }

    await db.SaveChangesAsync(ct);
  }
}

public record BatchApplyRequest(IEnumerable<string> JobIds);
