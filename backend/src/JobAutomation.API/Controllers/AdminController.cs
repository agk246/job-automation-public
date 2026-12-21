using JobAutomation.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace JobAutomation.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/[controller]")]
public class AdminController(IAppDbContext db) : ControllerBase
{
  // Matches time-like artefacts: ":05 AM", "9:05 AM", "10:30 PM" etc.
  private static readonly Regex TimeArtefactRx = new(
      @"^\d{0,2}:\d{2}\s*(AM|PM)$",
      RegexOptions.IgnoreCase | RegexOptions.Compiled);

  /// <summary>
  /// POST /api/admin/clean-job-fields
  /// One-time cleanup: removes timestamp artefacts and empty lines from
  /// Jobs.RequiredSkills, Jobs.NiceToHaveSkills, and Jobs.RolesAndResponsibilities.
  /// Safe to call multiple times — idempotent.
  /// </summary>
  [HttpPost("clean-job-fields")]
  public async Task<IActionResult> CleanJobFields(CancellationToken ct)
  {
    var jobs = await db.Jobs.ToListAsync(ct);

    var updated = 0;
    foreach (var job in jobs)
    {
      var reqCleaned  = CleanField(job.RequiredSkills);
      var niceCleaned = CleanField(job.NiceToHaveSkills);
      var rolesCleaned = CleanField(job.RolesAndResponsibilities);

      if (reqCleaned   == job.RequiredSkills &&
          niceCleaned  == job.NiceToHaveSkills &&
          rolesCleaned == job.RolesAndResponsibilities)
        continue;

      job.RequiredSkills          = reqCleaned;
      job.NiceToHaveSkills        = niceCleaned;
      job.RolesAndResponsibilities = rolesCleaned;
      updated++;
    }

    if (updated > 0)
      await db.SaveChangesAsync(ct);

    return Ok(new { JobsUpdated = updated, TotalJobs = jobs.Count });
  }

  private static string? CleanField(string? raw)
  {
    if (string.IsNullOrWhiteSpace(raw)) return raw;

    var lines = raw
        .Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
        .Select(l => l.Trim())
        .Where(l => l.Length > 0 && !IsArtefact(l))
        .ToArray();

    return lines.Length == 0 ? null : string.Join("\n", lines);
  }

  private static bool IsArtefact(string line)
  {
    // Time patterns: "9:05 AM", ":05 AM", "10:30 PM"
    if (TimeArtefactRx.IsMatch(line)) return true;

    // Pure numbers or very short non-alpha tokens
    if (line.Length <= 3 && !line.Any(char.IsLetter)) return true;

    return false;
  }
}
