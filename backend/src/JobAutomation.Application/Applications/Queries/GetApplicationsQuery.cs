using JobAutomation.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobAutomation.Application.Applications.Queries;

// Returns a flat list matching the frontend Application model
public record GetApplicationsQuery(string UserId) : IRequest<IEnumerable<ApplicationFlatDto>>;

public record ApplicationFlatDto(
    int Id,
    string AppId,            // Real Guid — used for delete
    string JobId,
    string Title,
    string Company,
    string? Location,
    string Url,
    string Status,           // "applied" | "skipped" | "error" (lowercase enum name)
    string? AppliedAt,       // ISO 8601 string
    string? TailoredResume,  // Latest tailored resume for this job (null if never optimized)
    int? MatchScore,         // Score from the latest resume optimization
    string? OptimizedAt);    // When the latest resume version was created

// Stats query
public record GetApplicationStatsQuery(string UserId) : IRequest<ApplicationStatsDto>;

public record ApplicationStatsDto(
    int Total,
    int Saved,
    int Applied,
    int Skipped,
    int Errors,
    int AppliedToday);

// ── Handlers ──────────────────────────────────────────────────────────────────

public class GetApplicationsQueryHandler(IAppDbContext db)
    : IRequestHandler<GetApplicationsQuery, IEnumerable<ApplicationFlatDto>>
{
  public async Task<IEnumerable<ApplicationFlatDto>> Handle(GetApplicationsQuery q, CancellationToken ct)
  {
    // Show jobs the user has acted on: optimized, applied, skipped, or error.
    // Excludes auto-created Saved entries from job-search scraping.
    var visibleStatuses = new[]
    {
      Domain.Enums.ApplicationStatus.Optimized,
      Domain.Enums.ApplicationStatus.Applied,
      Domain.Enums.ApplicationStatus.Skipped,
      Domain.Enums.ApplicationStatus.Error,
      Domain.Enums.ApplicationStatus.PhoneScreen,
      Domain.Enums.ApplicationStatus.Interview,
      Domain.Enums.ApplicationStatus.TechnicalTest,
      Domain.Enums.ApplicationStatus.Offer,
      Domain.Enums.ApplicationStatus.Rejected,
      Domain.Enums.ApplicationStatus.Withdrawn,
    };

    // Fetch latest resume version per (JobId, UserId) for sorting + display
    //var latestVersions = await db.ResumeVersions
    //    .AsNoTracking()
    //    .Where(v => v.UserId == q.UserId)
    //    .GroupBy(v => v.JobId)
    //    .Select(g => new
    //    {
    //      JobId         = g.Key,
    //      TailoredResume = g.OrderByDescending(v => v.CreatedAt).Select(v => v.TailoredResume).FirstOrDefault(),
    //      MatchScore    = g.OrderByDescending(v => v.CreatedAt).Select(v => (int?)v.MatchScoreAfter).FirstOrDefault(),
    //      OptimizedAt   = (DateTime?)g.Max(v => v.CreatedAt),
    //    })
    //    .ToDictionaryAsync(x => x.JobId!.Value, ct);


    var latestVersions = await db.ResumeVersions
    .AsNoTracking()
    .Where(v => v.UserId == q.UserId && v.JobId != null)  // ← exclude null JobIds
    .GroupBy(v => v.JobId)
    .Select(g => new
    {
      JobId = g.Key,
      TailoredResume = g.OrderByDescending(v => v.CreatedAt).Select(v => v.TailoredResume).FirstOrDefault(),
      MatchScore = g.OrderByDescending(v => v.CreatedAt).Select(v => (int?)v.MatchScoreAfter).FirstOrDefault(),
      OptimizedAt = (DateTime?)g.Max(v => v.CreatedAt),
    })
    .ToDictionaryAsync(x => x.JobId!.Value, ct);

    var apps = await db.JobApplications
        .AsNoTracking()
        .Where(a => a.UserId == q.UserId && visibleStatuses.Contains(a.Status))
        .Include(a => a.Job)
        .ToListAsync(ct);

    return apps
        .Select(a =>
        {
          latestVersions.TryGetValue(a.JobId, out var rv);
          return new ApplicationFlatDto(
              Math.Abs(a.Id.GetHashCode() % 100000),
              a.Id.ToString(),
              a.JobId.ToString(),
              a.Job.Title,
              a.Job.Company,
              a.Job.Location,
              a.Job.Url,
              a.Status.ToString().ToLower(),
              a.AppliedAt.HasValue ? a.AppliedAt.Value.ToString("O") : null,
              rv?.TailoredResume,
              rv?.MatchScore,
              rv?.OptimizedAt?.ToString("O"));
        })
        .OrderByDescending(a => a.OptimizedAt ?? a.AppliedAt ?? string.Empty)
        .ToList();
  }
}

public class GetApplicationStatsQueryHandler(IAppDbContext db)
    : IRequestHandler<GetApplicationStatsQuery, ApplicationStatsDto>
{
  public async Task<ApplicationStatsDto> Handle(GetApplicationStatsQuery q, CancellationToken ct)
  {
    var today = DateTime.UtcNow.Date;

    var apps = await db.JobApplications
        .AsNoTracking()
        .Where(a => a.UserId == q.UserId &&
                    a.Status != Domain.Enums.ApplicationStatus.Saved)
        .Select(a => new { a.Status, a.AppliedAt })
        .ToListAsync(ct);

    return new ApplicationStatsDto(
        Total: apps.Count,
        Saved: apps.Count(a => a.Status == Domain.Enums.ApplicationStatus.Optimized),
        Applied: apps.Count(a => a.Status == Domain.Enums.ApplicationStatus.Applied),
        Skipped: apps.Count(a => a.Status == Domain.Enums.ApplicationStatus.Skipped),
        Errors: apps.Count(a => a.Status == Domain.Enums.ApplicationStatus.Error),
        AppliedToday: apps.Count(a =>
            a.Status == Domain.Enums.ApplicationStatus.Applied &&
            a.AppliedAt.HasValue &&
            a.AppliedAt.Value.Date == today));
  }
}
