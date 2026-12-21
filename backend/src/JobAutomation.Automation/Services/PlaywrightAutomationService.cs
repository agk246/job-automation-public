using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using JobAutomation.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace JobAutomation.Automation.Services;

public class PlaywrightAutomationService(
    ILogger<PlaywrightAutomationService> logger)
    : IAutomationService
{
  private const string LinkedInBaseUrl =
      "https://www.linkedin.com";



  // ============================================================
  // LOGIN
  // ============================================================

  // Normalize userId so all operations (login, search, apply) share the same folder
  private string NormalizeSessionId(string? userId) =>
      string.IsNullOrEmpty(userId) || userId == "dev-user" ? "default" : userId;

  private string SessionFolder(string userId) =>
      Path.Combine(Directory.GetCurrentDirectory(), "linkedin-session", NormalizeSessionId(userId));

  public Task ClearLinkedInSessionAsync(string userId)
  {
    var folder = SessionFolder(userId);
    if (Directory.Exists(folder))
    {
      Directory.Delete(folder, recursive: true);
      logger.LogInformation("Cleared LinkedIn session for user {UserId}", userId);
    }
    return Task.CompletedTask;
  }

  public async Task<(bool Success, string? Cookie, string? Error)>
      LoginWithCredentialsAsync(
          string email,
          string password,
          string userId,
          CancellationToken ct = default)
  {
    try
    {
      // Delete existing session so the browser always shows the login form
      // for this specific account — avoids reusing a previous account's session.
      var sessionFolder = SessionFolder(userId);
      if (Directory.Exists(sessionFolder))
        Directory.Delete(sessionFolder, recursive: true);

      Directory.CreateDirectory(sessionFolder);

      using var playwright = await Playwright.CreateAsync();

      await using var context =
          await playwright.Chromium
              .LaunchPersistentContextAsync(
                  sessionFolder,
                  new BrowserTypeLaunchPersistentContextOptions
                  {
                    Headless = false,
                    ViewportSize = null,
                    Args =
                      [
                          "--start-maximized",
                          "--disable-blink-features=AutomationControlled",
                          "--disable-infobars",
                          "--no-first-run",
                          "--no-default-browser-check",
                      ],
                    IgnoreDefaultArgs = ["--enable-automation"],
                  });

      await context.AddInitScriptAsync(
        "Object.defineProperty(navigator, 'webdriver', { get: () => undefined })");

      var page = context.Pages.FirstOrDefault() ?? await context.NewPageAsync();

      await page.GotoAsync(
          $"{LinkedInBaseUrl}/login",
          new PageGotoOptions { Timeout = 60000, WaitUntil = WaitUntilState.DOMContentLoaded });

      await page.FillAsync("#username", email);
      await page.FillAsync("#password", password);
      await page.ClickAsync("button[type=submit]");

      await page.WaitForURLAsync(
          url => url.Contains("/feed") || url.Contains("/checkpoint"),
          new PageWaitForURLOptions { Timeout = 60000 });

      if (page.Url.Contains("/checkpoint"))
        return (false, null, "needs-2fa");

      var cookies = await context.CookiesAsync();
      var liAt = cookies.FirstOrDefault(c => c.Name == "li_at");

      logger.LogInformation("LinkedIn login succeeded for {Email} (user {UserId})", email, userId);
      return (true, liAt?.Value, null);
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "LinkedIn login failed for {Email}", email);
      return (false, null, ex.Message);
    }
  }



  // ============================================================
  // OPEN JOB IN BROWSER
  // ============================================================

  public Task OpenJobInBrowserAsync(string url, string userId)
  {
    var sessionFolder = SessionFolder(NormalizeSessionId(userId));

    _ = Task.Run(async () =>
    {
      try
      {
        using var playwright = await Playwright.CreateAsync();

        await using var context = await playwright.Chromium.LaunchPersistentContextAsync(
            sessionFolder,
            new BrowserTypeLaunchPersistentContextOptions
            {
              Headless     = false,
              ViewportSize = null,
              // Suppress every automation signal Chromium exposes
              Args =
              [
                "--start-maximized",
                "--disable-blink-features=AutomationControlled",
                "--disable-infobars",
                "--no-first-run",
                "--no-default-browser-check",
                "--disable-extensions-except=",  // keep extension-less but don't add --disable-extensions
              ],
              // Mimic a real Chrome installation
              IgnoreDefaultArgs = ["--enable-automation"],
            });

        // Override navigator.webdriver so LinkedIn JS checks return undefined
        await context.AddInitScriptAsync(
          "Object.defineProperty(navigator, 'webdriver', { get: () => undefined })");

        var page = context.Pages.FirstOrDefault() ?? await context.NewPageAsync();

        await page.GotoAsync(url, new PageGotoOptions
        {
          Timeout    = 30000,
          WaitUntil  = WaitUntilState.DOMContentLoaded,
        });

        // If LinkedIn kicked back to a login/authwall, stay there so the user
        // can log in manually inside this browser window.
        if (page.Url.Contains("/login") ||
            page.Url.Contains("/authwall") ||
            page.Url.Contains("/checkpoint"))
        {
          logger.LogWarning(
            "LinkedIn session expired on view — waiting for user to log in manually.");

          // Wait up to 3 min for the user to complete login, then navigate to the job
          await page.WaitForURLAsync("**/feed**",
            new PageWaitForURLOptions { Timeout = 180_000 });
          await page.GotoAsync(url);
        }

        // Keep the browser alive until the user closes it (up to 60 min)
        await Task.Delay(TimeSpan.FromMinutes(60));
      }
      catch (Exception ex)
      {
        logger.LogWarning(ex, "OpenJobInBrowserAsync failed for {Url}", url);
      }
    });

    return Task.CompletedTask;
  }


  // ============================================================
  // SEARCH JOBS
  // ============================================================


  public async Task<LinkedInSearchResult> SearchLinkedInJobsAsync(
    LinkedInSearchParams q,
    CancellationToken ct = default)
  {
    var jobs = new List<Job>();
    var sessionExpired = false;

    var keywords =
        q.Keywords?.Trim() ?? "";

    var location =
        q.Location?.Trim() ?? "";

    // Use a stable folder so Apply can reuse the same logged-in session.
    var sessionUserId = q.UserId == Guid.Empty ? "default" : q.UserId.ToString();

    using var playwright =
        await Playwright.CreateAsync();


    var sessionFolder = SessionFolder(sessionUserId);
    Directory.CreateDirectory(sessionFolder);


    await using var context =
        await playwright.Chromium
            .LaunchPersistentContextAsync(
                sessionFolder,
                new BrowserTypeLaunchPersistentContextOptions
                {
                  // Headless so the user never sees a browser window during search.
                  // Only LoginWithCredentialsAsync uses Headless=false.
                  Headless = true,
                  Args =
                    [
                        "--disable-blink-features=AutomationControlled",
                        "--no-sandbox",
                        "--disable-setuid-sandbox"
                    ]
                });


    var page =
        context.Pages.FirstOrDefault()
        ?? await context.NewPageAsync();


    try
    {
      // f_LF=f_AL restricts results to Easy Apply jobs only.
      // When EasyApplyOnly=false (the default) all matching jobs are returned
      // so the user sees the full LinkedIn result set.
      var easyApplyParam = q.EasyApplyOnly ? "&f_LF=f_AL" : string.Empty;
      var url =
          $"https://www.linkedin.com/jobs/search/?" +
          $"keywords={Uri.EscapeDataString(keywords)}" +
          $"&location={Uri.EscapeDataString(location)}" +
          easyApplyParam;


      await page.GotoAsync(
          url,
          new PageGotoOptions
          {
            Timeout = 90000,
            WaitUntil = WaitUntilState.DOMContentLoaded
          });


      // Session expired — fail fast instead of waiting for invisible login.
      // The user must reconnect LinkedIn in Settings.
      if (page.Url.Contains("/login") ||
          page.Url.Contains("/checkpoint") ||
          page.Url.Contains("/authwall"))
      {
        logger.LogWarning(
            "LinkedIn session expired for user {UserId}. Reconnect via Settings.", sessionUserId);
        return new LinkedInSearchResult(jobs, SessionExpired: true);
      }


      // wait page body first
      await page.WaitForSelectorAsync(
          "body",
          new PageWaitForSelectorOptions
          {
            Timeout = 60000
          });


      // retry logic for job detection
      var jobsFound = false;

      for (int attempt = 0; attempt < 5; attempt++)
      {
        ct.ThrowIfCancellationRequested();

        var count =
            await page.Locator(
                "a[href*='/jobs/view/']")
                .CountAsync();

        if (count > 0)
        {
          jobsFound = true;
          break;
        }

        logger.LogWarning(
            "Retry loading jobs... attempt {Attempt}",
            attempt + 1);

        // scroll slowly
        await page.Mouse.WheelAsync(0, 3000);

        await Task.Delay(2500, ct);
      }


      if (!jobsFound)
      {
        logger.LogWarning(
            "No jobs detected after retries");

        return new LinkedInSearchResult(jobs);
      }


      // Extract all visible job cards from the current page DOM (no scroll needed).
      const string extractJobsJs = @"() => {
          const results = [];
          const seen = new Set();
          document.querySelectorAll('a[href*=""jobs/view""]').forEach(link => {
              try {
                  if (!link) return;
                  const href = link.href ? link.href.split('?')[0] : null;
                  if (!href || seen.has(href)) return;
                  seen.add(href);

                  const card = link.closest('li');

                  const titleEl =
                      link.querySelector('span[aria-hidden=""true""]') ||
                      link.querySelector('.job-card-list__title') ||
                      link.querySelector('strong');
                  let rawTitle = titleEl
                      ? titleEl.textContent.trim()
                      : (link.textContent || '').split('\n')[0].trim();
                  const titleLines = rawTitle.split('\n').map(l => l.trim()).filter(Boolean);
                  let title = titleLines.length > 0 ? titleLines[0] : rawTitle.trim();
                  const badgeSuffixes = [' (Verified job)', ' with verification', ' Verified'];
                  for (const sfx of badgeSuffixes) {
                      const idx = title.toLowerCase().indexOf(sfx.toLowerCase());
                      if (idx > 0) title = title.substring(0, idx).trim();
                  }
                  if (!title) return;

                  let company = '', location = '';
                  if (card) {
                      const companyEl =
                          card.querySelector('.artdeco-entity-lockup__subtitle') ||
                          card.querySelector('.job-card-container__primary-description') ||
                          card.querySelector('.job-card-container__company-name') ||
                          card.querySelector('[data-tracking-control-name*=""company""]') ||
                          card.querySelector('h4') ||
                          card.querySelector('.job-card-list__company-name');
                      const locationEl =
                          card.querySelector('.job-card-container__metadata-item') ||
                          card.querySelector('.job-search-card__location') ||
                          card.querySelector('.artdeco-entity-lockup__caption') ||
                          card.querySelector('[class*=""location""]');
                      company  = companyEl?.textContent?.trim() ?? '';
                      location = locationEl?.textContent?.trim() ?? '';
                  }

                  const easyApplyBadge =
                      card?.querySelector('.job-card-container__easy-apply-label') ||
                      card?.querySelector('[class*=""easy-apply""]') ||
                      card?.querySelector('.artdeco-inline-feedback') ||
                      Array.from(card?.querySelectorAll('span, li') || [])
                          .find(el => el.textContent && el.textContent.trim() === 'Easy Apply');
                  const cardText = card?.textContent || '';
                  const easyApply = !!(easyApplyBadge ||
                      cardText.includes('Easy Apply') || cardText.includes('EasyApply'));

                  results.push({ title, company, location, url: href, easyApply });
              } catch {}
          });
          return JSON.stringify(results);
      }";

      // Use LinkedIn's start= URL parameter (25 results per page) instead of DOM scrolling.
      // Scrolling in headless mode does not reliably trigger LinkedIn's lazy loader —
      // navigating to start=0, start=25, start=50 … is deterministic and works in headless.
      var jobsMap  = new Dictionary<string, LinkedInJobRaw>(StringComparer.OrdinalIgnoreCase);
      int targetCount  = q.MaxResults > 0 ? q.MaxResults : 25;
      const int liPageSize = 25;

      for (int pageStart = 0; jobsMap.Count < targetCount; pageStart += liPageSize)
      {
        if (pageStart > 0)
        {
          // Navigate to the next LinkedIn results page
          await page.GotoAsync(
              $"{url}&start={pageStart}",
              new PageGotoOptions { Timeout = 60000, WaitUntil = WaitUntilState.DOMContentLoaded });

          // Wait for job cards to appear (up to 5 × 2 s = 10 s)
          bool pageHasJobs = false;
          for (int attempt = 0; attempt < 5; attempt++)
          {
            if (await page.Locator("a[href*='/jobs/view/']").CountAsync() > 0)
            {
              pageHasJobs = true;
              break;
            }
            await Task.Delay(2000, ct);
          }

          if (!pageHasJobs)
          {
            logger.LogInformation("No job cards on page start={Start} — end of results", pageStart);
            break;
          }
        }

        // Small wait for any final lazy rendering before extraction
        await Task.Delay(1500, ct);

        int prevCount = jobsMap.Count;
        var batchJson = await page.EvaluateAsync<string>(extractJobsJs);

        if (!string.IsNullOrWhiteSpace(batchJson))
        {
          var batch = System.Text.Json.JsonSerializer.Deserialize<List<LinkedInJobRaw>>(batchJson);
          if (batch != null)
            foreach (var j in batch.Where(x => !string.IsNullOrWhiteSpace(x.Url)))
              jobsMap.TryAdd(j.Url!, j);
        }

        int newOnPage = jobsMap.Count - prevCount;
        logger.LogInformation(
            "LinkedIn page start={Start}: +{New} new cards, {Total} total (target {Target})",
            pageStart, newOnPage, jobsMap.Count, targetCount);

        if (newOnPage == 0)
        {
          logger.LogInformation("No new jobs from start={Start} — stopping pagination", pageStart);
          break;
        }
      }

      var rawJobs = jobsMap.Values.ToList();


      // Fetch detail pages in parallel (max 3 concurrent tabs)
      var limitedRawJobs = rawJobs.Take(q.MaxResults > 0 ? q.MaxResults : 25).ToList();
      using var semaphore = new SemaphoreSlim(3, 3);

      var detailTasks = limitedRawJobs.Select(r => Task.Run(async () =>
      {
        await semaphore.WaitAsync(ct);
        try
        {
          var details = await FetchJobDetailsAsync(context, CleanUrl(r.Url), ct);
          return (Raw: r, Details: details);
        }
        finally
        {
          semaphore.Release();
        }
      }, ct)).ToList();

      var results = await Task.WhenAll(detailTasks);

      foreach (var (r, details) in results)
      {
        // Use card data first; fall back to detail page data if card list returned empty values
        var title   = !string.IsNullOrWhiteSpace(r.Title)   ? r.Title   : details?.JobTitle   ?? "";
        var company = !string.IsNullOrWhiteSpace(r.Company) ? r.Company : details?.CompanyName ?? "";

        var job = new Job
        {
          Title     = title,
          Company   = company,
          Location  = r.Location ?? "",
          Url       = CleanUrl(r.Url),
          Source    = "LinkedIn",
          // Detail page button is the most reliable signal; fall back to card text
          EasyApply = details?.EasyApply ?? r.EasyApply,
          JobType   = JobType.FullTime
        };

        if (details != null)
        {
          job.Description            = details.Description;
          job.SeniorityLevel         = details.SeniorityLevel;
          job.EmploymentType         = details.EmploymentType;
          job.PostedDate             = details.PostedDate;
          job.ApplicantCount         = ParseApplicantCount(details.ApplicantText);
          job.CompanyIndustry        = details.Industries;
          job.JobType                = MapEmploymentType(details.EmploymentType);
          job.RolesAndResponsibilities = ExtractSection(details.Description,
              ["responsibilities", "what you'll do", "your role", "key responsibilities", "duties"]);
          job.RequiredSkills         = ExtractSection(details.Description,
              ["requirements", "qualifications", "required", "what you need", "must have", "minimum qualifications"]);
          job.NiceToHaveSkills       = ExtractSection(details.Description,
              ["preferred", "nice to have", "bonus", "plus", "desired"]);
          job.Benefits               = ExtractSection(details.Description,
              ["benefits", "perks", "what we offer", "compensation", "we offer"]);
        }

        jobs.Add(job);
      }

    }
    catch (Exception ex)
    {
      logger.LogError(
          ex,
          "LinkedIn scraping failed");
    }


    return new LinkedInSearchResult(jobs, SessionExpired: sessionExpired);
  }


//  public async Task<IEnumerable<Job>> SearchLinkedInJobsAsync(
//    LinkedInSearchParams q,
//    CancellationToken ct = default)
//  {
//    if (q == null)
//      throw new ArgumentNullException(nameof(q));

//    var jobs = new List<Job>();

//    var keywords =
//        q.Keywords?.Trim() ?? "";

//    var location =
//        q.Location?.Trim() ?? "";

//    var userId =
//        q.UserId == Guid.Empty
//            ? Guid.NewGuid()
//            : q.UserId;


//    using var playwright =
//        await Playwright.CreateAsync();


//    var sessionFolder =
//        Path.Combine(
//            Directory.GetCurrentDirectory(),
//            "linkedin-session",
//            userId.ToString());

//    Directory.CreateDirectory(sessionFolder);


//    await using var context =
//        await playwright.Chromium
//            .LaunchPersistentContextAsync(
//                sessionFolder,
//                new BrowserTypeLaunchPersistentContextOptions
//                {
//                  Headless = false,
//                  ViewportSize = null,

//                  Args =
//                    [
//                        "--start-maximized",
//                        "--disable-blink-features=AutomationControlled"
//                    ]
//                });


//    var page =
//        context.Pages.FirstOrDefault()
//        ?? await context.NewPageAsync();


//    try
//    {
//      var url =
//          $"https://www.linkedin.com/jobs/search/?" +
//          $"keywords={Uri.EscapeDataString(keywords)}" +
//          $"&location={Uri.EscapeDataString(location)}";


//      await page.GotoAsync(
//          url,
//          new PageGotoOptions
//          {
//            Timeout = 60000,
//            WaitUntil = WaitUntilState.DOMContentLoaded
//          });


//      // login required
//      if (page.Url.Contains("/login") ||
//          page.Url.Contains("/checkpoint") ||
//          page.Url.Contains("/authwall"))
//      {
//        await page.GotoAsync(
//            "https://www.linkedin.com/login");

//        await page.WaitForURLAsync(
//            "**feed**",
//            new PageWaitForURLOptions
//            {
//              Timeout = 180000
//            });

//        await page.GotoAsync(url);
//      }


//      // wait job links
//      await page.WaitForSelectorAsync(
//          "a[href*='/jobs/view/']",
//          new PageWaitForSelectorOptions
//          {
//            Timeout = 60000
//          });


//      // scroll results
//      for (int i = 0; i < 8; i++)
//      {
//        ct.ThrowIfCancellationRequested();

//        await page.Mouse.WheelAsync(0, 2500);

//        await Task.Delay(1200, ct);
//      }


//      // extract jobs safely
//      var json =
//          await page.EvaluateAsync<string>(
//@"() => {

//    const results = [];

//    const seen = new Set();

//    const links =
//        document.querySelectorAll(
//            'a[href*=""jobs/view""]'
//        );

//    links.forEach(link => {

//        try {

//            if (!link)
//                return;

//            const href =
//                link.href
//                    ? link.href.split('?')[0]
//                    : null;

//            if (!href || seen.has(href))
//                return;

//            seen.add(href);

//            const card =
//                link.closest('li');

//            const title =
//                link.textContent
//                    ? link.textContent.trim()
//                    : '';

//            if (!title)
//                return;

//            let company = '';
//            let location = '';

//            if (card)
//            {
//                const companyEl =
//                    card.querySelector(
//                        '.job-card-container__primary-description'
//                    ) ||
//                    card.querySelector('h4');

//                const locationEl =
//                    card.querySelector(
//                        '.job-card-container__metadata-item'
//                    ) ||
//                    card.querySelector(
//                        '.job-search-card__location'
//                    );

//                company =
//                    companyEl &&
//                    companyEl.textContent
//                        ? companyEl.textContent.trim()
//                        : '';

//                location =
//                    locationEl &&
//                    locationEl.textContent
//                        ? locationEl.textContent.trim()
//                        : '';
//            }

//            const easyApply =
//                card &&
//                card.textContent
//                    ? card.textContent.includes('Easy Apply')
//                    : false;

//            results.push({

//                title: title ?? '',
//                company: company ?? '',
//                location: location ?? '',
//                url: href ?? '',
//                easyApply: easyApply ?? false

//            });

//        }
//        catch {}

//    });

//    return JSON.stringify(results);

//}");


//      var rawJobs =
//          string.IsNullOrWhiteSpace(json)
//              ? new List<LinkedInJobRaw>()
//              : System.Text.Json.JsonSerializer
//                  .Deserialize<List<LinkedInJobRaw>>(json)
//                  ?? new List<LinkedInJobRaw>();


//      foreach (var r in rawJobs)
//      {
//        jobs.Add(
//            new Job
//            {
//              Title =
//                    r.Title ?? "",

//              Company =
//                    r.Company ?? "",

//              Location =
//                    r.Location ?? "",

//              Url =
//                    CleanUrl(r.Url),

//              Source =
//                    "LinkedIn",

//              EasyApply =
//                    r.EasyApply,

//              JobType =
//                    JobType.FullTime
//            });

//        if (jobs.Count >= q.MaxResults)
//          break;
//      }

//    }
//    catch (Exception ex)
//    {
//      logger.LogError(
//          ex,
//          "LinkedIn scraping failed");
//    }


//    return jobs;
//  }


  // ============================================================
  // VALIDATE COOKIE
  // ============================================================

  public async Task<bool> ValidateCookieAsync(
      string cookie,
      CancellationToken ct = default)
  {
    using var playwright =
        await Playwright.CreateAsync();

    await using var browser =
        await playwright.Chromium.LaunchAsync();

    var context =
        await browser.NewContextAsync();

    await context.AddCookiesAsync(
    [
        new Cookie
            {
                Name = "li_at",
                Value = cookie,
                Domain = ".linkedin.com",
                Path = "/",
                Secure = true,
                HttpOnly = true,
                SameSite = SameSiteAttribute.None
            }
    ]);

    var page =
        await context.NewPageAsync();

    await page.GotoAsync(
        $"{LinkedInBaseUrl}/jobs/");

    return !page.Url.Contains("login");
  }



  // ============================================================
  // LEGACY SUPPORT
  // ============================================================

  public async Task<IEnumerable<Job>> ScrapeJobsAsync(
      string keyword,
      string location,
      CancellationToken ct = default)
  {
    var result = await SearchLinkedInJobsAsync(

        new LinkedInSearchParams(

            Keywords: keyword,
            Location: location,
            Remote: false,
            MaxResults: 25,
            DatePosted: "",
            ExperienceLevel: "",
            JobType: "",
            Blacklist: null,
            UserId: Guid.Empty

        ),

        ct);

    return result.Jobs;
  }



  // ============================================================
  // APPLY (NEXT PHASE)
  // ============================================================

  public async Task<ApplyResult> ApplyToJobAsync(
      Job job,
      UserProfile profile,
      CancellationToken ct = default)
  {
    if (!job.EasyApply)
      return new ApplyResult(job.Id.ToString(), "skipped", "Not an Easy Apply job");

    // Use same "default" folder as search so the LinkedIn session is shared
    var rawUserId = profile.UserId;
    var sessionUserId = string.IsNullOrEmpty(rawUserId) || rawUserId == "dev-user"
        ? "default"
        : rawUserId;

    using var playwright = await Playwright.CreateAsync();

    var sessionFolder = SessionFolder(sessionUserId);
    Directory.CreateDirectory(sessionFolder);

    await using var context = await playwright.Chromium.LaunchPersistentContextAsync(
        sessionFolder,
        new BrowserTypeLaunchPersistentContextOptions
        {
          Headless = false,
          ViewportSize = null,
          Args = ["--start-maximized", "--disable-blink-features=AutomationControlled"]
        });

    var page = context.Pages.FirstOrDefault() ?? await context.NewPageAsync();

    try
    {
      logger.LogInformation("Navigating to job: {Url}", job.Url);

      await page.GotoAsync(CleanUrl(job.Url), new PageGotoOptions
      {
        Timeout = 45_000,
        WaitUntil = WaitUntilState.DOMContentLoaded
      });

      // Hard redirect to login page — not authenticated at all
      if (page.Url.Contains("/login") || page.Url.Contains("/authwall"))
      {
        logger.LogWarning("Not authenticated, cannot apply to {JobId}", job.Id);
        return new ApplyResult(job.Id.ToString(), "error", "Not logged in to LinkedIn. Please connect your LinkedIn account first.");
      }

      await Task.Delay(2000, ct);

      // LinkedIn shows a sign-in popup/modal on public job pages when not logged in
      var signInModal = page.Locator(
          ".sign-in-modal, " +
          "div[data-test-modal='sign-in-modal'], " +
          "div.modal__overlay:has(button:has-text('Sign in')), " +
          "div:has(> h2:has-text('Sign in')):visible");

      if (await signInModal.CountAsync() > 0)
      {
        logger.LogWarning("LinkedIn sign-in popup detected for job {JobId} — session not authenticated", job.Id);
        return new ApplyResult(job.Id.ToString(), "error", "LinkedIn session expired. Go to Settings → Connect LinkedIn Account to re-authenticate.");
      }

      // ── Find Easy Apply button ────────────────────────────────────────
      var applyBtn = page.Locator(
          "button.jobs-apply-button, " +
          "button[aria-label*='Easy Apply'], " +
          ".jobs-s-apply button").First;

      if (await applyBtn.CountAsync() == 0)
      {
        logger.LogWarning("Easy Apply button not found for job {JobId}", job.Id);
        return new ApplyResult(job.Id.ToString(), "skipped", "Easy Apply button not found on page");
      }

      await applyBtn.ClickAsync(new LocatorClickOptions { Timeout = 5000 });
      logger.LogInformation("Clicked Easy Apply for: {Title}", job.Title);
      await Task.Delay(2000, ct);

      // If clicking Apply triggered a sign-in popup instead of the Easy Apply modal
      if (await signInModal.CountAsync() > 0)
      {
        logger.LogWarning("Sign-in popup appeared after clicking Apply for {JobId}", job.Id);
        return new ApplyResult(job.Id.ToString(), "error", "LinkedIn session expired. Go to Settings → Connect LinkedIn Account to re-authenticate.");
      }

      // ── Walk through the modal (max 15 steps) ────────────────────────
      const int maxSteps = 15;

      for (int step = 0; step < maxSteps; step++)
      {
        ct.ThrowIfCancellationRequested();
        await Task.Delay(1200, ct);

        // Success: "Application submitted" or "sent" banner
        var successLocator = page.Locator(
            "h2:has-text('application was sent'), " +
            "h2:has-text('Application submitted'), " +
            ".artdeco-inline-feedback--success, " +
            ".jobs-post-apply-confirmation");

        if (await successLocator.CountAsync() > 0)
        {
          logger.LogInformation("Successfully applied to {Title} at {Company}", job.Title, job.Company);
          return new ApplyResult(job.Id.ToString(), "applied", "Application submitted successfully");
        }

        // Submit button (last step)
        var submitBtn = page.Locator("button[aria-label='Submit application']");
        if (await submitBtn.CountAsync() > 0 && await submitBtn.IsEnabledAsync())
        {
          logger.LogInformation("Clicking Submit for {Title}", job.Title);
          await submitBtn.ClickAsync(new LocatorClickOptions { Timeout = 5000 });
          await Task.Delay(2500, ct);

          // Check for success after submit
          if (await successLocator.CountAsync() > 0)
            return new ApplyResult(job.Id.ToString(), "applied", "Application submitted successfully");

          // LinkedIn sometimes just closes the modal on success
          var modalGone = await page.Locator(".jobs-easy-apply-modal, .artdeco-modal").CountAsync() == 0;
          if (modalGone)
            return new ApplyResult(job.Id.ToString(), "applied", "Application submitted");

          return new ApplyResult(job.Id.ToString(), "applied", "Submit clicked");
        }

        // Review step — one more click before submit
        var reviewBtn = page.Locator("button[aria-label='Review your application']");
        if (await reviewBtn.CountAsync() > 0 && await reviewBtn.IsEnabledAsync())
        {
          await reviewBtn.ClickAsync(new LocatorClickOptions { Timeout = 5000 });
          continue;
        }

        // Next step button
        var nextBtn = page.Locator(
            "button[aria-label='Continue to next step'], " +
            "button[aria-label='Next'], " +
            "button[aria-label*='next step']").First;

        if (await nextBtn.CountAsync() > 0 && await nextBtn.IsEnabledAsync())
        {
          await nextBtn.ClickAsync(new LocatorClickOptions { Timeout = 5000 });
          continue;
        }

        // No recognisable button found — stop to avoid filling unexpected forms
        logger.LogWarning("Apply stuck at step {Step} for job {JobId} — no actionable button found", step + 1, job.Id);
        return new ApplyResult(job.Id.ToString(), "skipped",
            $"Stopped at step {step + 1}: unrecognised form content. Please complete manually.");
      }

      return new ApplyResult(job.Id.ToString(), "skipped", "Exceeded max form steps");
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "Apply failed for job {JobId}", job.Id);
      return new ApplyResult(job.Id.ToString(), "error", ex.Message);
    }
  }



  // ============================================================
  // FETCH JOB DETAIL PAGE
  // ============================================================

  private async Task<LinkedInJobDetails?> FetchJobDetailsAsync(
      IBrowserContext context,
      string jobUrl,
      CancellationToken ct)
  {
    if (string.IsNullOrWhiteSpace(jobUrl)) return null;

    var page = await context.NewPageAsync();
    try
    {
      await page.GotoAsync(jobUrl, new PageGotoOptions
      {
        Timeout = 45_000,
        WaitUntil = WaitUntilState.DOMContentLoaded
      });

      // If redirected to login, skip this job
      if (page.Url.Contains("/login") || page.Url.Contains("/authwall"))
      {
        logger.LogWarning("Detail page redirected to login for {Url}", jobUrl);
        return null;
      }

      // Wait for description container to appear (up to 10 s)
      try
      {
        await page.WaitForSelectorAsync(
            "#job-details, .jobs-description__content, .jobs-description-content, " +
            ".jobs-box__html-content, article.jobs-description__container",
            new PageWaitForSelectorOptions { Timeout = 10_000 });
      }
      catch
      {
        // Selector not found — still try to extract whatever is on the page
      }

      // Scroll a bit so lazy-loaded content renders
      await page.Mouse.WheelAsync(0, 800);
      await Task.Delay(1200, ct);

      // Click "See more" / "Show more" if the description is truncated
      try
      {
        var seeMore = page.Locator(
            "button.jobs-description__footer-button, " +
            "button[aria-label*='more'], " +
            "button.show-more-less-html__button--more");
        if (await seeMore.CountAsync() > 0)
          await seeMore.First.ClickAsync(new LocatorClickOptions { Timeout = 3000 });
        await Task.Delay(600, ct);
      }
      catch { /* ignore */ }

      var details = await page.EvaluateAsync<LinkedInJobDetails>("""
        () => {
          // ── Description ─────────────────────────────────────────────────
          // Tries all known LinkedIn selectors (authenticated + public views)
          const descSelectors = [
            '#job-details',
            '.jobs-description-content__text',
            '.jobs-description__content',
            '.jobs-description-content',
            '.jobs-box__html-content',
            'article.jobs-description__container',
            '.description__text',
            '.show-more-less-html__markup',
            '[data-job-description]',
            '.job-details-about-the-job-module__description',
            '.jobs-description',
            'section.jobs-description',
            '[class*="about-the-job"]',
            '[class*="job-details-about"]'
          ];

          // Footer/nav noise to exclude from any fallback
          const noisePatterns = [
            'linkedin corporation', 'help center', 'accessibility', 'talent solutions',
            'community guidelines', 'privacy & terms', 'ad choices', 'marketing solutions',
            'safety center', 'select language', 'العربية', 'go to your settings'
          ];
          const isNoise = (txt) => noisePatterns.some(p => txt.toLowerCase().includes(p));

          let descEl = null;
          for (const sel of descSelectors) {
            const el = document.querySelector(sel);
            const txt = (el?.innerText || '').trim();
            if (el && txt.length > 50 && !isNoise(txt)) { descEl = el; break; }
          }

          // Fallback: search only inside the main content area, never footer/nav
          if (!descEl) {
            const mainContainers = [
              document.querySelector('main'),
              document.querySelector('[role="main"]'),
              document.querySelector('.scaffold-layout__main'),
              document.querySelector('.job-view-layout'),
              document.body
            ].filter(Boolean);

            const container = mainContainers[0];
            let maxLen = 0;
            container.querySelectorAll('section, article, div').forEach(el => {
              if (['NAV','HEADER','FOOTER','SCRIPT','STYLE'].includes(el.tagName)) return;
              // Skip elements that contain the footer text
              const closest = el.closest('footer, nav, header, [role="navigation"], [role="contentinfo"]');
              if (closest) return;
              const txt = (el.innerText || '').trim();
              if (txt.length > maxLen && txt.length > 200 && el.children.length < 50 && !isNoise(txt)) {
                maxLen = txt.length;
                descEl = el;
              }
            });
          }
          const description = descEl?.innerText?.trim() || '';

          // ── Job criteria (seniority, type, industries) ────────────────
          // Authenticated view: job insight pills
          const criteriaMap = {};

          // Old public view: .description__job-criteria-item
          document.querySelectorAll('.description__job-criteria-item').forEach(item => {
            const label = item.querySelector('.description__job-criteria-subheader')?.innerText?.trim().toLowerCase() || '';
            const value = item.querySelector('.description__job-criteria-text')?.innerText?.trim() || '';
            if (label) criteriaMap[label] = value;
          });

          // New authenticated view: job insight spans / lis
          // e.g. ".job-details-jobs-unified-top-card__job-insight"
          const insightSelectors = [
            '.job-details-jobs-unified-top-card__job-insight',
            '.jobs-unified-top-card__job-insight',
            'li.jobs-unified-top-card__workplace-type',
            'li.job-details-jobs-unified-top-card__workplace-type'
          ];
          for (const sel of insightSelectors) {
            document.querySelectorAll(sel).forEach(el => {
              const text = el.innerText?.trim() || '';
              if (!text) return;
              const lower = text.toLowerCase();
              if (lower.includes('full-time') || lower.includes('part-time') ||
                  lower.includes('contract') || lower.includes('temporary') ||
                  lower.includes('internship'))
                criteriaMap['employment type'] = criteriaMap['employment type'] || text;
              if (lower.includes('entry') || lower.includes('associate') ||
                  lower.includes('mid') || lower.includes('senior') ||
                  lower.includes('director') || lower.includes('executive'))
                criteriaMap['seniority level'] = criteriaMap['seniority level'] || text;
            });
          }

          // Fallback: look for text patterns in top-card area
          const topCard = document.querySelector(
            '.jobs-unified-top-card__job-insight-view-model-secondary, ' +
            '.jobs-unified-top-card__metadata-container, ' +
            '.job-details-jobs-unified-top-card__primary-description'
          );
          if (topCard) {
            const txt = topCard.innerText || '';
            const typeMatch = txt.match(/Full-time|Part-time|Contract|Temporary|Internship/i);
            const seniorMatch = txt.match(/Entry level|Associate|Mid-Senior|Senior|Director|Executive/i);
            if (typeMatch && !criteriaMap['employment type'])
              criteriaMap['employment type'] = typeMatch[0];
            if (seniorMatch && !criteriaMap['seniority level'])
              criteriaMap['seniority level'] = seniorMatch[0];
          }

          // ── Applicant count ───────────────────────────────────────────
          const applicantSelectors = [
            '.num-applicants__caption',
            '.jobs-unified-top-card__applicant-count',
            '.job-details-jobs-unified-top-card__applicant-count',
            '[class*="num-applicants"]',
            '[class*="applicant-count"]'
          ];
          let applicantText = '';
          for (const sel of applicantSelectors) {
            const el = document.querySelector(sel);
            if (el?.innerText?.trim()) { applicantText = el.innerText.trim(); break; }
          }

          // ── Posted date ───────────────────────────────────────────────
          const postedSelectors = [
            '.jobs-unified-top-card__posted-date',
            '.job-details-jobs-unified-top-card__primary-description-without-tagline time',
            '.posted-time-ago__text',
            'span.tvm__text--neutral',
            'span[class*="posted"]',
            'time[datetime]'
          ];
          let postedDate = '';
          for (const sel of postedSelectors) {
            const el = document.querySelector(sel);
            if (el?.innerText?.trim()) { postedDate = el.innerText.trim(); break; }
            if (el?.getAttribute?.('datetime')) { postedDate = el.getAttribute('datetime'); break; }
          }

          // Detect Easy Apply button on the detail page — most reliable signal
          const easyApplyBtn =
            document.querySelector('button.jobs-apply-button[aria-label*="Easy Apply"]') ||
            document.querySelector('button[aria-label*="Easy Apply"]') ||
            document.querySelector('.jobs-apply-button--top-card') ||
            Array.from(document.querySelectorAll('button'))
              .find(b => b.textContent?.trim() === 'Easy Apply');

          // ── Company name from detail page (fallback if card list missed it) ──
          const companySelectors = [
            '.job-details-jobs-unified-top-card__company-name a',
            '.job-details-jobs-unified-top-card__company-name',
            '.jobs-unified-top-card__company-name a',
            '.jobs-unified-top-card__company-name',
            '.topcard__org-name-link',
            '.topcard__flavor a',
            'a[data-tracking-control-name*="company"]'
          ];
          let companyName = '';
          for (const sel of companySelectors) {
            const el = document.querySelector(sel);
            const txt = el?.innerText?.trim() || '';
            if (txt) { companyName = txt; break; }
          }

          // ── Job title from detail page ─────────────────────────────────
          const titleSelectors = [
            '.job-details-jobs-unified-top-card__job-title h1',
            '.jobs-unified-top-card__job-title h1',
            '.topcard__title',
            'h1.jobs-unified-top-card__job-title'
          ];
          let jobTitle = '';
          for (const sel of titleSelectors) {
            const el = document.querySelector(sel);
            const txt = el?.innerText?.trim() || '';
            if (txt) { jobTitle = txt; break; }
          }
          jobTitle = jobTitle.split('\n')[0].trim();
          const titleBadges = [' (Verified job)', ' with verification', ' Verified'];
          for (const sfx of titleBadges) {
            const idx = jobTitle.toLowerCase().indexOf(sfx.toLowerCase());
            if (idx > 0) jobTitle = jobTitle.substring(0, idx).trim();
          }

          return {
            description:    description,
            employmentType: criteriaMap['employment type'] || '',
            seniorityLevel: criteriaMap['seniority level'] || '',
            industries:     criteriaMap['industries'] || '',
            jobFunction:    criteriaMap['job function'] || '',
            applicantText:  applicantText,
            postedDate:     postedDate,
            easyApply:      !!easyApplyBtn,
            companyName:    companyName,
            jobTitle:       jobTitle
          };
        }
        """);

      logger.LogInformation(
          "Detail fetched {Url}: descLen={Len}, seniority={Seniority}, type={Type}, posted={Posted}",
          jobUrl,
          details?.Description?.Length ?? 0,
          details?.SeniorityLevel,
          details?.EmploymentType,
          details?.PostedDate);

      // If we got nothing useful, dump for diagnosis
      if (string.IsNullOrWhiteSpace(details?.Description))
      {
        var dump = Path.Combine(Path.GetTempPath(), $"linkedin_detail_{Path.GetFileName(jobUrl)}.html");
        var html = await page.ContentAsync();
        await File.WriteAllTextAsync(dump, html, ct);
        logger.LogWarning("Empty description — page dumped to {Dump} (URL={ActualUrl})", dump, page.Url);
      }

      return details;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Could not fetch details for {Url}", jobUrl);
      return null;
    }
    finally
    {
      await page.CloseAsync();
    }
  }

  // ============================================================
  // HELPERS
  // ============================================================

  private static bool IsLoggedOut(IPage page)
  {
    return page.Url.Contains("/login") ||
           page.Url.Contains("/checkpoint") ||
           page.Url.Contains("/authwall");
  }


  private static async Task AutoScrollAsync(
      IPage page,
      CancellationToken ct)
  {
    for (int i = 0; i < 8; i++)
    {
      ct.ThrowIfCancellationRequested();

      await page.Mouse.WheelAsync(
          0,
          2500);

      await Task.Delay(
          1200,
          ct);
    }
  }


  private static string CleanUrl(string? url)
  {
    if (string.IsNullOrWhiteSpace(url)) return "";
    return url.Split('?')[0];
  }

  /// <summary>
  /// Extracts a section from job description text by matching common section headers.
  /// Returns lines from the matched header until the next recognized header.
  /// </summary>
  private static string? ExtractSection(string? description, string[] headers)
  {
    if (string.IsNullOrWhiteSpace(description)) return null;

    var allSectionHeaders = new[]
    {
      "responsibilities", "what you'll do", "your role", "key responsibilities", "duties",
      "requirements", "qualifications", "required", "what you need", "must have", "minimum qualifications",
      "preferred", "nice to have", "bonus", "plus", "desired",
      "benefits", "perks", "what we offer", "compensation", "we offer",
      "about", "overview", "description", "the role", "position overview", "about the role",
      "about the job", "what you will do", "your responsibilities"
    };

    var lines = description.Split('\n');
    int startLine = -1;

    for (int i = 0; i < lines.Length; i++)
    {
      var trimmed = lines[i].Trim().ToLowerInvariant().TrimEnd(':').TrimEnd('.');
      if (headers.Any(h => trimmed == h || trimmed.StartsWith(h + " ")))
      {
        startLine = i + 1;
        break;
      }
    }

    if (startLine < 0 || startLine >= lines.Length) return null;

    var sectionLines = new List<string>();
    for (int i = startLine; i < lines.Length; i++)
    {
      var trimmed = lines[i].Trim().ToLowerInvariant().TrimEnd(':').TrimEnd('.');
      bool isNextSection = i > startLine &&
          allSectionHeaders.Any(h => trimmed == h || trimmed == h + ":");
      if (isNextSection) break;
      sectionLines.Add(lines[i]);
    }

    var result = string.Join("\n", sectionLines).Trim();
    return string.IsNullOrWhiteSpace(result) ? null : result;
  }

  private static int? ParseApplicantCount(string? text)
  {
    if (string.IsNullOrWhiteSpace(text)) return null;
    var match = Regex.Match(text, @"[\d,]+");
    if (!match.Success) return null;
    if (int.TryParse(match.Value.Replace(",", ""), out var n)) return n;
    return null;
  }

  private static JobType MapEmploymentType(string? type) =>
      type?.ToLowerInvariant() switch
      {
        "part-time"  => JobType.PartTime,
        "contract"   => JobType.Contract,
        "temporary"  => JobType.Contract,
        "internship" => JobType.FullTime,
        _            => JobType.FullTime
      };
}



// ============================================================
// DTO
// ============================================================

public sealed class LinkedInJobRaw
{
  [JsonPropertyName("title")]
  public string? Title { get; set; }

  [JsonPropertyName("company")]
  public string? Company { get; set; }

  [JsonPropertyName("location")]
  public string? Location { get; set; }

  [JsonPropertyName("url")]
  public string? Url { get; set; }

  [JsonPropertyName("easyApply")]
  public bool EasyApply { get; set; }
}

public sealed class LinkedInJobDetails
{
  [JsonPropertyName("description")]
  public string Description { get; set; } = "";

  [JsonPropertyName("employmentType")]
  public string EmploymentType { get; set; } = "";

  [JsonPropertyName("seniorityLevel")]
  public string SeniorityLevel { get; set; } = "";

  [JsonPropertyName("industries")]
  public string Industries { get; set; } = "";

  [JsonPropertyName("jobFunction")]
  public string JobFunction { get; set; } = "";

  [JsonPropertyName("applicantText")]
  public string ApplicantText { get; set; } = "";

  [JsonPropertyName("postedDate")]
  public string PostedDate { get; set; } = "";

  [JsonPropertyName("easyApply")]
  public bool EasyApply { get; set; }

  [JsonPropertyName("companyName")]
  public string CompanyName { get; set; } = "";

  [JsonPropertyName("jobTitle")]
  public string JobTitle { get; set; } = "";
}
