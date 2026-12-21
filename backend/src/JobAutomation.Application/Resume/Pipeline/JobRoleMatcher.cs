namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Result of matching the JD's required role against the candidate's resume roles.
/// Drives Summary title framing and EXPERIENCE bullet reframing in the prompt.
/// </summary>
public record RoleMatchResult(
    string  TargetRole,            // The role the JD is hiring for
    string? CandidateRole,         // Best-matching role from resume
    int     TargetSeniority,       // 0–6 numeric level
    int     CandidateSeniority,    // 0–6 numeric level
    string  SeniorityAlignment,    // "match" | "under" | "over"
    string  DomainAlignment,       // "match" | "adjacent" | "different"
    string  SuggestedSummaryTitle, // Honest title for Summary sentence 1
    string  ReframeHint);          // Specific AI instruction for title reframing

/// <summary>
/// Matches the target job role from the JD against the candidate's experience titles.
/// Produces alignment metadata and a concrete AI reframing instruction.
///
/// Design rules:
///   • Never suggest fabricating a title the candidate has not earned.
///   • If seniority is under by ≤1 level, keep candidate seniority — honest framing.
///   • If over-qualified by ≥2 levels, keep JD title — hiring manager decides.
///   • Domain and tech words are adopted from JD if candidate has a genuine basis.
/// </summary>
public static class JobRoleMatcher
{
  // ── Seniority level map ───────────────────────────────────────────────
  private static readonly Dictionary<string, int> SeniorityMap =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["intern"]      = 0, ["trainee"]  = 0, ["fresher"]   = 0, ["graduate"]   = 0,
        ["junior"]      = 1, ["jr"]       = 1, ["entry"]     = 1, ["associate"]  = 1,
        ["mid"]         = 2, ["middle"]   = 2, ["ii"]        = 2,
        ["senior"]      = 3, ["sr"]       = 3, ["iii"]       = 3,
        ["lead"]        = 4, ["staff"]    = 4, ["principal"] = 5,
        ["architect"]   = 5, ["head"]     = 5, ["director"]  = 6, ["vp"]         = 6,
      };

  private static readonly string[] SeniorityLabels =
      ["Intern", "Junior", "Mid-level", "Senior", "Lead", "Principal", "Director"];

  // ── Domain / function word groups ─────────────────────────────────────
  private static readonly HashSet<string> BackendDomains   = new(StringComparer.OrdinalIgnoreCase)
      { "backend", "server", "api", "microservices", "cloud", "platform", "systems" };
  private static readonly HashSet<string> FrontendDomains  = new(StringComparer.OrdinalIgnoreCase)
      { "frontend", "front-end", "ui", "ux", "web", "mobile" };
  private static readonly HashSet<string> DataDomains      = new(StringComparer.OrdinalIgnoreCase)
      { "data", "analytics", "bi", "ml", "ai", "machine learning" };
  private static readonly HashSet<string> DevOpsDomains    = new(StringComparer.OrdinalIgnoreCase)
      { "devops", "infrastructure", "sre", "reliability", "cloud" };

  // ── Main entry ─────────────────────────────────────────────────────────

  public static RoleMatchResult Match(
      string          jdTitle,
      List<string>    jdRoles,
      ResumeMetadata  candidate)
  {
    // Choose the most specific JD role (prefer from RequiredRoles, fall back to title)
    var targetRole = jdRoles.Count > 0
        ? PickBestJdRole(jdRoles, jdTitle)
        : jdTitle;

    if (string.IsNullOrWhiteSpace(targetRole))
      targetRole = jdTitle;

    var targetLevel  = ExtractSeniority(targetRole);
    var targetDomain = ExtractDomain(targetRole);
    var targetFunc   = ExtractFunction(targetRole);
    var targetTech   = ExtractTech(targetRole);

    // Find closest candidate role
    var candidateRole = candidate.JobTitles.Count > 0
        ? candidate.LatestJobTitle ?? candidate.JobTitles[0]
        : null;

    var candidateLevel  = candidateRole is not null
        ? ExtractSeniority(candidateRole)
        : FallbackSeniority(candidate.SeniorityLevel, candidate.TotalYearsExperience);

    var candidateDomain = candidateRole is not null ? ExtractDomain(candidateRole) : "general";

    // ── Compute alignments ────────────────────────────────────────────
    var levelDiff = targetLevel - candidateLevel;
    var seniorityAlignment = levelDiff switch
    {
        <= -1 => "over",
        0     => "match",
        _     => "under"
    };

    var domainAlignment = ComputeDomainAlignment(targetDomain, candidateDomain);

    // ── Build suggested title for Summary sentence 1 ──────────────────
    // Rule: keep candidate's earned seniority; adopt JD domain + function if genuine
    var suggestedSeniority = candidateLevel switch
    {
      0 => "Junior",
      1 => "Junior",
      2 => "",           // "Software Engineer" without prefix reads as mid
      3 => "Senior",
      4 => "Lead",
      5 => "Principal",
      _ => "Senior"
    };

    // Adopt tech / domain from JD only if candidate has skills in that area
    var adoptTech    = targetTech is not null && HasTechBasis(candidate.Skills, targetTech)
        ? targetTech + " "
        : string.Empty;
    var adoptDomain  = targetDomain != "general" && domainAlignment != "different"
        ? targetDomain + " "
        : string.Empty;

    var suggestedTitle = string.IsNullOrWhiteSpace(suggestedSeniority)
        ? $"{adoptTech}{adoptDomain}{targetFunc}"
        : $"{suggestedSeniority} {adoptTech}{adoptDomain}{targetFunc}";

    suggestedTitle = suggestedTitle.Trim();
    if (string.IsNullOrWhiteSpace(suggestedTitle))
      suggestedTitle = targetRole;

    // ── Build reframe hint for prompt ─────────────────────────────────
    var reframeHint = BuildReframeHint(
        targetRole, candidateRole, suggestedTitle,
        seniorityAlignment, domainAlignment,
        targetLevel, candidateLevel);

    return new RoleMatchResult(
        TargetRole:           targetRole,
        CandidateRole:        candidateRole,
        TargetSeniority:      targetLevel,
        CandidateSeniority:   candidateLevel,
        SeniorityAlignment:   seniorityAlignment,
        DomainAlignment:      domainAlignment,
        SuggestedSummaryTitle: suggestedTitle,
        ReframeHint:          reframeHint);
  }

  // ── Reframe hint builder ──────────────────────────────────────────────

  private static string BuildReframeHint(
      string targetRole,
      string? candidateRole,
      string suggestedTitle,
      string seniorityAlignment,
      string domainAlignment,
      int targetLevel,
      int candidateLevel)
  {
    var parts = new List<string>();

    // Title to use in Summary
    parts.Add($"Summary sentence 1: use '{suggestedTitle}' as the target role title.");

    // Seniority framing
    parts.Add(seniorityAlignment switch
    {
      "match" =>
          "Seniority matches — frame all experience at this level confidently.",
      "under" when (targetLevel - candidateLevel) == 1 =>
          $"Candidate is one seniority level below target. " +
          $"Emphasise leadership moments, architectural decisions, and mentoring in bullets to close the gap. " +
          $"Do NOT use '{SeniorityLabel(targetLevel)}' in any title — only in aspirational phrasing.",
      "under" =>
          $"Candidate is {targetLevel - candidateLevel} levels below target. " +
          $"Highlight the most impactful, ownership-heavy contributions. " +
          $"Do NOT upgrade titles — frame impact, not level.",
      "over" =>
          $"Candidate is more senior than the role requires. " +
          $"Emphasise mentoring, collaboration, and delivery — avoid making role seem beneath candidate.",
      _ => string.Empty
    });

    // Domain framing
    if (domainAlignment == "adjacent")
      parts.Add($"Candidate's domain is adjacent to '{targetRole}'. " +
                $"Reframe overlapping responsibilities using the job's vocabulary. " +
                $"Connect transferable experience explicitly.");
    else if (domainAlignment == "different")
      parts.Add($"Candidate comes from a different domain. " +
                $"Lead with transferable skills and engineering fundamentals. " +
                $"Avoid domain-specific jargon from the candidate's past industry.");

    // Role title preservation
    parts.Add("Keep original company names, job titles, and dates in EXPERIENCE unchanged — only Summary and bullet framing change.");

    return string.Join("\n  ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
  }

  // ── Helpers ───────────────────────────────────────────────────────────

  private static string PickBestJdRole(List<string> jdRoles, string fallbackTitle)
  {
    // Prefer roles that contain seniority + function words (most specific)
    return jdRoles
        .OrderByDescending(r => ScoreRoleSpecificity(r))
        .First();
  }

  private static int ScoreRoleSpecificity(string role)
  {
    var score = 0;
    var words = role.ToLowerInvariant().Split(' ', '-', '/', '|');
    foreach (var w in words)
    {
      if (SeniorityMap.ContainsKey(w)) score += 3;
      if (FunctionWords.Contains(w))   score += 2;
      if (TechWords.ContainsKey(w))    score += 2;
    }
    return score;
  }

  private static int ExtractSeniority(string title)
  {
    var lower = title.ToLowerInvariant();
    // Longest-match wins
    foreach (var (key, val) in SeniorityMap.OrderByDescending(kv => kv.Key.Length))
    {
      if (lower.Contains(key)) return val;
    }
    return 2; // default mid-level
  }

  private static int FallbackSeniority(string seniorityLabel, int? years)
  {
    if (SeniorityMap.TryGetValue(seniorityLabel, out var v)) return v;
    return years switch { >= 8 => 3, >= 4 => 2, >= 1 => 1, _ => 2 };
  }

  private static string SeniorityLabel(int level) =>
      level >= 0 && level < SeniorityLabels.Length ? SeniorityLabels[level] : "Senior";

  // Domain extraction
  private static string ExtractDomain(string title)
  {
    var lower = title.ToLowerInvariant();
    if (BackendDomains.Any(d  => lower.Contains(d)))  return "Backend";
    if (FrontendDomains.Any(d => lower.Contains(d)))  return "Frontend";
    if (DataDomains.Any(d     => lower.Contains(d)))  return "Data";
    if (DevOpsDomains.Any(d   => lower.Contains(d)))  return "DevOps";
    return "general";
  }

  // Domain alignment
  private static string ComputeDomainAlignment(string jdDomain, string candidateDomain)
  {
    if (jdDomain == candidateDomain)   return "match";
    if (jdDomain == "general" || candidateDomain == "general") return "adjacent";
    // Backend ↔ DevOps / Backend ↔ Data are adjacent
    var adjacent = new HashSet<(string, string)>
    {
      ("Backend", "DevOps"), ("DevOps", "Backend"),
      ("Backend", "Data"),   ("Data", "Backend"),
      ("Backend", "general"),("general", "Backend"),
    };
    return adjacent.Contains((jdDomain, candidateDomain)) ? "adjacent" : "different";
  }

  // Function word extraction (engineer, developer, analyst…)
  private static string ExtractFunction(string title)
  {
    var lower = title.ToLowerInvariant();
    foreach (var func in FunctionWords.OrderByDescending(f => f.Length))
      if (lower.Contains(func)) return Capitalize(func);
    return "Engineer";
  }

  // Tech word extraction (Java, .NET, Python…)
  private static string? ExtractTech(string title)
  {
    var lower = title.ToLowerInvariant();
    foreach (var (key, canonical) in TechWords)
      if (lower.Contains(key)) return canonical;
    return null;
  }

  private static bool HasTechBasis(List<string> candidateSkills, string tech)
  {
    var techLower = tech.ToLowerInvariant();
    return candidateSkills.Any(s => s.ToLowerInvariant().Contains(techLower));
  }

  private static string Capitalize(string s) =>
      string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];

  // ── Word lists ─────────────────────────────────────────────────────────

  private static readonly HashSet<string> FunctionWords = new(StringComparer.OrdinalIgnoreCase)
  {
    "engineer", "developer", "programmer", "architect", "analyst", "consultant",
    "specialist", "manager", "lead", "head", "director", "scientist", "technician"
  };

  private static readonly Dictionary<string, string> TechWords =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["java"]       = "Java",     [".net"]    = ".NET",    ["python"]  = "Python",
        ["node"]       = "Node.js",  ["react"]   = "React",   ["angular"] = "Angular",
        ["go"]         = "Go",       ["kotlin"]  = "Kotlin",  ["scala"]   = "Scala",
        ["ruby"]       = "Ruby",     ["php"]     = "PHP",     ["c#"]      = "C#",
        ["typescript"] = "TypeScript",["rust"]   = "Rust",
      };
}
