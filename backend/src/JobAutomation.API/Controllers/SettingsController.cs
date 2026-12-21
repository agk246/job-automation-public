using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobAutomation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SettingsController(IAppDbContext db) : ControllerBase
{
  private string UserId =>
      User.FindFirstValue(ClaimTypes.NameIdentifier)!;

  // GET /api/settings
  [HttpGet]
  public async Task<IActionResult> Get(CancellationToken ct)
  {
    var settings = await db.UserSettings
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.UserId == UserId, ct);

    return Ok(new
    {
      hasCookie = !string.IsNullOrEmpty(settings?.LinkedInCookie),
      profile = settings is null ? null : new
      {
        name = settings.Name,
        email = settings.Email,
        phone = settings.Phone,
        yearsOfExperience = settings.YearsOfExperience,
        desiredSalary = settings.DesiredSalary,
        workAuthorization = settings.WorkAuthorization,
        willingToRelocate = settings.WillingToRelocate,
      },
      skillProfile = settings is null ? null : new
      {
        primarySkills    = settings.PrimarySkillsCsv,
        secondarySkills  = settings.SecondarySkillsCsv,
        preferredJobTitle = settings.PreferredJobTitle,
      },
      searchPreferences = settings is null ? null : new
      {
        keywords        = settings.SearchKeywords,
        location        = settings.SearchLocation,
        experienceLevel = settings.SearchExperienceLevel,
        datePosted      = settings.SearchDatePosted,
        maxResults      = settings.SearchMaxResults,
        blacklist       = settings.SearchBlacklist,
        remote          = settings.SearchRemoteOnly,
      },
      platforms = new
      {
        linkedIn = !string.IsNullOrEmpty(settings?.LinkedInCookie),
        dice     = !string.IsNullOrEmpty(settings?.DiceCookie),
        naukri   = !string.IsNullOrEmpty(settings?.NaukriEmail),
        indeed   = !string.IsNullOrEmpty(settings?.IndeedCookie),
      }
    });
  }

  // PUT /api/settings
  [HttpPut]
  public async Task<IActionResult> Save([FromBody] SaveSettingsRequest req, CancellationToken ct)
  {
    var settings = await db.UserSettings
        .FirstOrDefaultAsync(s => s.UserId == UserId, ct);

    if (settings is null)
    {
      settings = new UserSettings { UserId = UserId };
      db.UserSettings.Add(settings);
    }

    if (req.Profile is not null)
    {
      settings.Name = req.Profile.Name;
      settings.Email = req.Profile.Email;
      settings.Phone = req.Profile.Phone;
      settings.YearsOfExperience = req.Profile.YearsOfExperience;
      settings.DesiredSalary = req.Profile.DesiredSalary;
      settings.WorkAuthorization = req.Profile.WorkAuthorization;
      settings.WillingToRelocate = req.Profile.WillingToRelocate;
    }

    if (!string.IsNullOrWhiteSpace(req.CookieValue))
      settings.LinkedInCookie = req.CookieValue;

    // Platform credentials
    if (req.Platforms is not null)
    {
      if (req.Platforms.DiceCookie is not null)
        settings.DiceCookie = req.Platforms.DiceCookie.Length > 0 ? req.Platforms.DiceCookie : null;
      if (req.Platforms.NaukriEmail is not null)
        settings.NaukriEmail = req.Platforms.NaukriEmail.Length > 0 ? req.Platforms.NaukriEmail : null;
      if (req.Platforms.NaukriPassword is not null)
        settings.NaukriPassword = req.Platforms.NaukriPassword.Length > 0 ? req.Platforms.NaukriPassword : null;
      if (req.Platforms.IndeedCookie is not null)
        settings.IndeedCookie = req.Platforms.IndeedCookie.Length > 0 ? req.Platforms.IndeedCookie : null;
    }

    if (req.SkillProfile is not null)
    {
      settings.PrimarySkillsCsv    = req.SkillProfile.PrimarySkills;
      settings.SecondarySkillsCsv  = req.SkillProfile.SecondarySkills;
      settings.PreferredJobTitle   = req.SkillProfile.PreferredJobTitle;
    }

    if (req.SearchPreferences is not null)
    {
      settings.SearchKeywords        = req.SearchPreferences.Keywords;
      settings.SearchLocation        = req.SearchPreferences.Location;
      settings.SearchExperienceLevel = req.SearchPreferences.ExperienceLevel;
      settings.SearchDatePosted      = req.SearchPreferences.DatePosted;
      settings.SearchMaxResults      = req.SearchPreferences.MaxResults > 0 ? req.SearchPreferences.MaxResults : 25;
      settings.SearchBlacklist       = req.SearchPreferences.Blacklist;
      settings.SearchRemoteOnly      = req.SearchPreferences.Remote;
    }

    settings.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    return Ok(new { message = "Settings saved." });
  }
}

public record SaveSettingsRequest(ProfilePayload? Profile, string? CookieValue, SearchPreferencesPayload? SearchPreferences, PlatformCredentialsPayload? Platforms, SkillProfilePayload? SkillProfile);

public record SkillProfilePayload(
    string? PrimarySkills,
    string? SecondarySkills,
    string? PreferredJobTitle);

public record PlatformCredentialsPayload(
    string? DiceCookie,
    string? NaukriEmail,
    string? NaukriPassword,
    string? IndeedCookie);

public record ProfilePayload(
    string? Name,
    string? Email,
    string? Phone,
    int? YearsOfExperience,
    decimal? DesiredSalary,
    string? WorkAuthorization,
    bool WillingToRelocate);

public record SearchPreferencesPayload(
    string? Keywords,
    string? Location,
    string? ExperienceLevel,
    string? DatePosted,
    int MaxResults,
    string? Blacklist,
    bool Remote);
