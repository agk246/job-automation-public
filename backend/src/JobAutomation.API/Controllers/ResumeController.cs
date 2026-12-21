using JobAutomation.Application.Resume.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using JobAutomation.Application.Common.Interfaces;

namespace JobAutomation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ResumeController(ISender mediator, IAppDbContext db) : ControllerBase
{
  private string UserId =>
      User.FindFirstValue(ClaimTypes.NameIdentifier)!;

  // POST /api/resume/optimize
  // Pass jobId to use all structured fields, OR rawJobText for manual paste
  [HttpPost("optimize")]
  public async Task<IActionResult> Optimize(
      [FromBody] OptimizeResumeRequest req, CancellationToken ct)
  {
    if (string.IsNullOrWhiteSpace(req.ResumeText))
      return BadRequest("Resume text is required.");

    if (!req.JobId.HasValue && string.IsNullOrWhiteSpace(req.RawJobText))
      return BadRequest("Either jobId or rawJobText is required.");

    var result = await mediator.Send(
        new OptimizeResumeCommand(UserId, req.ResumeText, req.JobId, req.RawJobText), ct);

    return Ok(result);
  }

  // POST /api/resume/multi-role
  // Generates N role-specific resume variants in parallel (default top-3 detected roles)
  [HttpPost("multi-role")]
  public async Task<IActionResult> MultiRole(
      [FromBody] MultiRoleOptimizeRequest req, CancellationToken ct)
  {
    if (string.IsNullOrWhiteSpace(req.ResumeText))
      return BadRequest("Resume text is required.");

    var result = await mediator.Send(
        new MultiRoleOptimizeCommand(UserId, req.ResumeText, req.JobId, req.RawJobText, req.TopN ?? 3), ct);

    return Ok(result);
  }

  // POST /api/resume/extract
  // AI-powered structured extraction of job requirements into TechnicalSkills / Tools / SoftSkills / Responsibilities
  [HttpPost("extract")]
  public async Task<IActionResult> Extract(
      [FromBody] ExtractJobRequest req, CancellationToken ct)
  {
    string jobText;

    if (req.JobId.HasValue)
    {
      var job = await db.Jobs
          .AsNoTracking()
          .FirstOrDefaultAsync(j => j.Id == req.JobId.Value, ct);

      if (job is null) return NotFound($"Job {req.JobId} not found.");

      jobText = string.Join("\n\n",
          new[] { job.RequiredSkills, job.RolesAndResponsibilities, job.NiceToHaveSkills, job.Description }
          .Where(s => !string.IsNullOrWhiteSpace(s)));
    }
    else if (!string.IsNullOrWhiteSpace(req.RawJobText))
    {
      jobText = req.RawJobText;
    }
    else
    {
      return BadRequest("Either jobId or rawJobText is required.");
    }

    var extraction = await mediator.Send(
        new Application.Resume.Queries.ExtractJobQuery(jobText), ct);

    return Ok(extraction);
  }

  // GET /api/resume/jobs?q=java  — jobs saved in DB for job picker in the UI
  // Returns only the current user's jobs (via JobApplication).
  // If the user has a skill profile, jobs are pre-filtered to those matching
  // primary or secondary skills. The optional ?q= param further filters by title/company.
  [HttpGet("jobs")]
  public async Task<IActionResult> GetJobs([FromQuery] string? q, CancellationToken ct)
  {
    // Load the user's skill profile for relevance filtering
    var settings = await db.UserSettings
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.UserId == UserId, ct);

    var profileSkills = ParseCsv(settings?.PrimarySkillsCsv)
        .Concat(ParseCsv(settings?.SecondarySkillsCsv))
        .Select(s => s.ToLowerInvariant())
        .Distinct()
        .ToList();

    // Fetch all user's jobs with dates and latest tailored resume (if any)
    var allJobs = await db.Jobs
        .AsNoTracking()
        .Where(j => j.Applications.Any(a => a.UserId == UserId))
        .OrderByDescending(j => j.CreatedAt)
        .Take(500)
        .Select(j => new
        {
          id         = j.Id,
          title      = j.Title,
          company    = j.Company,
          tags       = j.Tags,
          postedDate = j.PostedDate,
          createdAt  = j.CreatedAt,
          hasDetails = !string.IsNullOrEmpty(j.RequiredSkills) ||
                       !string.IsNullOrEmpty(j.RolesAndResponsibilities),
          tailoredResume = db.ResumeVersions
              .Where(v => v.JobId == j.Id && v.UserId == UserId)
              .OrderByDescending(v => v.CreatedAt)
              .Select(v => v.TailoredResume)
              .FirstOrDefault(),
          lastAppliedAt = db.JobApplications
              .Where(a => a.JobId == j.Id && a.UserId == UserId)
              .OrderByDescending(a => a.UpdatedAt)
              .Select(a => (DateTime?)a.UpdatedAt)
              .FirstOrDefault(),
          applicationStatus = db.JobApplications
              .Where(a => a.JobId == j.Id && a.UserId == UserId)
              .OrderByDescending(a => a.UpdatedAt)
              .Select(a => a.Status.ToString())
              .FirstOrDefault(),
        })
        .ToListAsync(ct);

    // Keyword search: title, company, tags, or description (broad match)
    var filtered = allJobs.AsEnumerable();

    if (!string.IsNullOrWhiteSpace(q))
    {
      var ql = q.Trim();
      filtered = filtered.Where(j =>
          j.title  .Contains(ql, StringComparison.OrdinalIgnoreCase) ||
          j.company.Contains(ql, StringComparison.OrdinalIgnoreCase) ||
          j.tags   .Contains(ql, StringComparison.OrdinalIgnoreCase));
    }

    // Sort: profile-matching jobs float to top, rest follow by recency
    // Never hide a saved job — profile skills are a ranking hint, not a hard filter
    var jobs = filtered
        .OrderByDescending(j => profileSkills.Count > 0 &&
            profileSkills.Any(s =>
                j.title.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                j.tags .Contains(s, StringComparison.OrdinalIgnoreCase)))
        .Take(100)
        .Select(j => new
        {
          j.id,
          j.title,
          j.company,
          j.hasDetails,
          j.tailoredResume,
          createdAt         = j.createdAt.ToString("yyyy-MM-dd"),
          postedDate        = j.postedDate,
          lastAppliedAt     = j.lastAppliedAt.HasValue ? j.lastAppliedAt.Value.ToString("yyyy-MM-dd") : null,
          applicationStatus = j.applicationStatus,
        })
        .ToList();

    return Ok(jobs);
  }

  private static List<string> ParseCsv(string? csv) =>
      string.IsNullOrWhiteSpace(csv) ? [] :
      [..csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => s.Length > 0)];

  // GET /api/resume/market-skills?domain=Backend
  // Returns all discovered skills grouped by category, optionally filtered by domain
  [HttpGet("market-skills")]
  public async Task<IActionResult> GetMarketSkills(
      [FromQuery] string? domain, CancellationToken ct)
  {
    var result = await mediator.Send(new Application.Resume.Queries.GetMarketSkillsQuery(domain), ct);
    return Ok(result);
  }

  // GET /api/resume/versions
  [HttpGet("versions")]
  public async Task<IActionResult> GetVersions(CancellationToken ct)
  {
    var versions = await db.ResumeVersions
        .AsNoTracking()
        .Where(v => v.UserId == UserId)
        .OrderByDescending(v => v.CreatedAt)
        .Select(v => new
        {
          v.Id,
          v.JobTitle,
          v.Company,
          v.MatchScoreBefore,
          v.MatchScoreAfter,
          createdAt = v.CreatedAt.ToString("O"),
        })
        .ToListAsync(ct);

    return Ok(versions);
  }

  // GET /api/resume/versions/{id}
  [HttpGet("versions/{id:guid}")]
  public async Task<IActionResult> GetVersion(Guid id, CancellationToken ct)
  {
    var v = await db.ResumeVersions
        .AsNoTracking()
        .FirstOrDefaultAsync(v => v.Id == id && v.UserId == UserId, ct);

    if (v is null) return NotFound();

    return Ok(new
    {
      v.Id, v.JobTitle, v.Company,
      v.OriginalResume, v.TailoredResume, v.Suggestions,
      v.MatchScoreBefore, v.MatchScoreAfter,
      v.ExtractedKeywords, v.MatchedSkills, v.MissingSkills,
      createdAt = v.CreatedAt.ToString("O"),
    });
  }
}

public record OptimizeResumeRequest(
    string ResumeText,
    Guid? JobId = null,
    string? RawJobText = null);

public record ExtractJobRequest(
    Guid? JobId = null,
    string? RawJobText = null);

public record MultiRoleOptimizeRequest(
    string  ResumeText,
    Guid?   JobId      = null,
    string? RawJobText = null,
    int?    TopN       = 3);
