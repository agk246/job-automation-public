using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobAutomation.Application.Jobs.Queries;

public record SearchJobsQuery(
    string Keywords,
    string? Location,
    bool Remote,
    int MaxResults,
    string? ExperienceLevel,
    string? DatePosted,
    string? Blacklist,
    string UserId = "dev-user",
    bool LocalOnly = false,
    bool EasyApplyOnly = false) : IRequest<JobSearchResult>;

public record JobSearchResult(IEnumerable<JobDto> Jobs, bool SessionExpired = false);

public record JobDto(
    string Id,
    string Title,
    string Company,
    string Location,
    string Url,
    bool EasyApply,
    string Status,                     // pending | applied | skipped | error
    string? Salary,
    string? JobType,
    int? MatchScore,
    string? CreatedAt,
    string? Description,
    string? RolesAndResponsibilities,
    string? RequiredSkills,
    string? NiceToHaveSkills,
    string? Benefits,
    string? SeniorityLevel,
    string? EmploymentType,
    string? PostedDate,
    int? ApplicantCount,
    string? CompanyIndustry);

public record PagedResult<T>(IEnumerable<T> Data, int TotalCount, int PageNumber, int PageSize);

public class SearchJobsQueryHandler(IAppDbContext db, IAutomationService automation)
    : IRequestHandler<SearchJobsQuery, JobSearchResult>
{
  public async Task<JobSearchResult> Handle(SearchJobsQuery q, CancellationToken ct)
  {
    var sessionExpired = false;

    if (!q.LocalOnly)
    {
      // Pass Guid.Empty when no real user — automation layer maps this to "default" session folder
      Guid userId = Guid.TryParse(q.UserId, out var parsedId) ? parsedId : Guid.Empty;

      // Trigger LinkedIn scrape → store new jobs
      var scrapeResult = await automation.SearchLinkedInJobsAsync(
          new LinkedInSearchParams(
              Keywords:        q.Keywords.Trim(),
              Location:        (q.Location ?? string.Empty).Trim(),
              Remote:          q.Remote,
              MaxResults:      q.MaxResults,
              DatePosted:      q.DatePosted ?? string.Empty,
              ExperienceLevel: q.ExperienceLevel ?? string.Empty,
              JobType:         string.Empty,
              Blacklist:       q.Blacklist,
              UserId:          userId,
              EasyApplyOnly:   q.EasyApplyOnly),
          ct);

      sessionExpired = scrapeResult.SessionExpired;

      foreach (var job in scrapeResult.Jobs)
      {
        var existing = await db.Jobs.FirstOrDefaultAsync(j => j.Url == job.Url, ct);
        if (existing is null)
        {
          db.Jobs.Add(job);
          existing = job;
        }
        else
        {
          // Update fields that may have been empty on a prior scrape
          if (string.IsNullOrWhiteSpace(existing.Description) && !string.IsNullOrWhiteSpace(job.Description))
            existing.Description = job.Description;
          if (string.IsNullOrWhiteSpace(existing.Company) && !string.IsNullOrWhiteSpace(job.Company))
            existing.Company = job.Company;
          if (string.IsNullOrWhiteSpace(existing.RolesAndResponsibilities) && !string.IsNullOrWhiteSpace(job.RolesAndResponsibilities))
            existing.RolesAndResponsibilities = job.RolesAndResponsibilities;
          if (string.IsNullOrWhiteSpace(existing.RequiredSkills) && !string.IsNullOrWhiteSpace(job.RequiredSkills))
            existing.RequiredSkills = job.RequiredSkills;
          if (string.IsNullOrWhiteSpace(existing.NiceToHaveSkills) && !string.IsNullOrWhiteSpace(job.NiceToHaveSkills))
            existing.NiceToHaveSkills = job.NiceToHaveSkills;
          if (string.IsNullOrWhiteSpace(existing.Benefits) && !string.IsNullOrWhiteSpace(job.Benefits))
            existing.Benefits = job.Benefits;
          if (string.IsNullOrWhiteSpace(existing.SeniorityLevel) && !string.IsNullOrWhiteSpace(job.SeniorityLevel))
            existing.SeniorityLevel = job.SeniorityLevel;
          if (string.IsNullOrWhiteSpace(existing.EmploymentType) && !string.IsNullOrWhiteSpace(job.EmploymentType))
            existing.EmploymentType = job.EmploymentType;
        }

        // Auto-create a Saved application for this user so it appears in the Applications page
        var appExists = await db.JobApplications
            .AnyAsync(a => a.JobId == existing.Id && a.UserId == q.UserId, ct);

        if (!appExists)
        {
          db.JobApplications.Add(new Domain.Entities.JobApplication
          {
            JobId  = existing.Id,
            UserId = q.UserId,
            Status = Domain.Enums.ApplicationStatus.Saved,
          });
        }
      }

      if (scrapeResult.Jobs.Any())
        await db.SaveChangesAsync(ct);
    }

    // Query DB — blacklist filter at DB level, keyword filter in memory (OR-per-token)
    var query = db.Jobs.AsNoTracking();

    // Remote filter is handled by LinkedIn's search API during scraping.
    // Do NOT re-filter by location in the DB — LinkedIn often stores remote jobs
    // with a city location (e.g. "Washington, DC") even when they are remote.

    // Blacklist filter (DB-level; can always be translated)
    if (!string.IsNullOrWhiteSpace(q.Blacklist))
    {
      var bl = q.Blacklist.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
      foreach (var blocked in bl)
        query = query.Where(j => !j.Company.Contains(blocked));
    }

    // Fetch ordered rows; keyword filter applied in memory so OR-per-token works
    // without requiring EF Core to translate dynamic predicates.
    var allDbJobs = await query
        .OrderByDescending(j => j.CreatedAt)
        .ToListAsync(ct);

    // Keyword filter: job matches if ANY token appears in title, company, or description.
    // Searching "Java Angular .NET" returns jobs that mention Java OR Angular OR .NET.
    IEnumerable<Job> filtered = allDbJobs;
    if (!string.IsNullOrWhiteSpace(q.Keywords))
    {
      var tokens = q.Keywords
          .Trim()
          .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
          .Distinct(StringComparer.OrdinalIgnoreCase)
          .ToArray();

      filtered = allDbJobs.Where(j =>
          tokens.Any(t =>
              j.Title.Contains(t, StringComparison.OrdinalIgnoreCase) ||
              j.Company.Contains(t, StringComparison.OrdinalIgnoreCase) ||
              (j.Description?.Contains(t, StringComparison.OrdinalIgnoreCase) ?? false)));
    }

    var jobs = filtered
        .Take(q.MaxResults > 0 ? q.MaxResults : 25)
        .ToList();

    var dtos = jobs.Select(j => new JobDto(
        j.Id.ToString(),
        j.Title,
        j.Company,
        j.Location,
        j.Url,
        j.EasyApply,
        j.IsApplied ? "applied" : "pending",
        j.Salary,
        j.JobType.ToString(),
        j.MatchScore,
        j.CreatedAt.ToString("O"),
        j.Description,
        j.RolesAndResponsibilities,
        j.RequiredSkills,
        j.NiceToHaveSkills,
        j.Benefits,
        j.SeniorityLevel,
        j.EmploymentType,
        j.PostedDate,
        j.ApplicantCount,
        j.CompanyIndustry));

    return new JobSearchResult(dtos, sessionExpired);
  }
}
