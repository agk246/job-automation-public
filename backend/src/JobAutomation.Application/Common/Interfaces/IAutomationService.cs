using JobAutomation.Domain.Entities;

namespace JobAutomation.Application.Common.Interfaces;

public interface IAutomationService
{
  // Legacy scraper (non-LinkedIn)
  Task<IEnumerable<Job>> ScrapeJobsAsync(string keyword, string location, CancellationToken ct = default);

  // LinkedIn Easy Apply
  Task<LinkedInSearchResult> SearchLinkedInJobsAsync(LinkedInSearchParams p, CancellationToken ct = default);
  Task<ApplyResult> ApplyToJobAsync(Job job, UserProfile profile, CancellationToken ct = default);

  // Opens a URL in the user's stored LinkedIn session browser (Headless=false, fire-and-forget)
  Task OpenJobInBrowserAsync(string url, string userId);

  // LinkedIn authentication
  Task<(bool Success, string? Cookie, string? Error)> LoginWithCredentialsAsync(string email, string password, string userId, CancellationToken ct = default);
  Task<bool> ValidateCookieAsync(string cookie, CancellationToken ct = default);
  Task ClearLinkedInSessionAsync(string userId);
}

public record LinkedInSearchResult(IEnumerable<Job> Jobs, bool SessionExpired = false);

public record LinkedInSearchParams(
    string  Keywords,
    string  Location,
    bool    Remote,
    int     MaxResults,
    string  DatePosted,
    string  ExperienceLevel,
    string  JobType,
    string? Blacklist,
    Guid    UserId,
    bool    EasyApplyOnly = false);

public record UserProfile(
    string? Name,
    string? Email,
    string? Phone,
    int? YearsOfExperience,
    decimal? DesiredSalary,
    string? WorkAuthorization,
    bool WillingToRelocate,
    string? UserId = null);

public record ApplyResult(string JobId, string Status, string? Message = null);
