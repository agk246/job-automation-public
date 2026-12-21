using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Step 2 — Maps every job-required skill against the candidate resume.
///
/// Classification logic (in priority order):
///   DIRECT  1. Verbatim phrase match (case-insensitive)
///           2. Known alias match   (e.g. "ef core" ↔ "entity framework")
///   PARTIAL 3. TransferabilityMap hit (e.g. React → Angular)
///           4. Significant-word overlap (≥1 word with ≥4 chars)
///   GAP     5. No trace found
///
/// Evidence string explains WHY the classification was made, so the caller
/// can surface it to the user (and pass it to the AI prompt).
/// </summary>
public static class ResumeSkillMapper
{
  // ── Known canonical aliases (both directions) ─────────────────────────
  private static readonly Dictionary<string, string[]> _aliases =
    new(StringComparer.OrdinalIgnoreCase)
    {
      // .NET / Java
      ["ef core"]          = ["entity framework", "entityframework", "efcore"],
      ["entity framework"] = ["ef core", "efcore", "entityframeworkcore"],
      [".net core"]        = [".net", "dotnet core", "dotnet", "asp.net core", "aspnet"],
      ["asp.net core"]     = [".net core", ".net", "aspnet", "aspnetcore"],
      ["web api"]          = ["webapi", "rest api", "restful api", "http api"],
      ["spring boot"]      = ["spring", "springframework", "spring framework"],
      ["hibernate"]        = ["jpa", "java persistence", "orm"],
      ["j2ee"]             = ["java ee", "jakarta ee", "java enterprise edition", "j2 ee"],
      ["java ee"]          = ["j2ee", "jakarta ee", "java enterprise"],
      ["jakarta ee"]       = ["j2ee", "java ee"],
      ["ibm mq"]           = ["jms", "mq", "message queue", "activemq", "rabbitmq"],
      ["jms"]              = ["ibm mq", "activemq", "rabbitmq", "kafka", "messaging"],
      ["maven"]            = ["mvn"],
      ["gradle"]           = ["gradle build"],
      // Databases
      ["sql server"]       = ["mssql", "t-sql", "tsql", "ms sql", "sqlserver"],
      ["postgresql"]       = ["postgres", "pg"],
      ["mongodb"]          = ["mongo", "mongo db"],
      ["elasticsearch"]    = ["elastic search", "opensearch", "elk"],
      ["redis"]            = ["redis cache", "elasticache"],
      // Cloud / DevOps
      ["azure devops"]     = ["ado", "tfs", "team foundation"],
      ["kubernetes"]       = ["k8s", "container orchestration"],
      ["docker"]           = ["containerisation", "containerization"],
      ["terraform"]        = ["iac", "infrastructure as code"],
      ["ci/cd"]            = ["continuous integration", "continuous delivery", "continuous deployment"],
      ["github actions"]   = ["gh actions", "gha"],
      ["aws"]              = ["amazon web services", "amazon aws"],
      ["azure"]            = ["microsoft azure", "ms azure"],
      // Frontend
      ["javascript"]       = ["js", "ecmascript", "es6", "es2015"],
      ["typescript"]       = ["ts"],
      ["node.js"]          = ["nodejs", "node js"],
      ["react"]            = ["reactjs", "react.js"],
      ["angular"]          = ["angularjs", "angular js", "ng"],
      // Auth / Security
      ["oauth2"]           = ["oauth", "oauth 2.0", "openid connect", "oidc"],
      ["jwt"]              = ["json web token", "bearer token"],
      // Messaging
      ["apache kafka"]     = ["kafka", "event streaming"],
      ["rabbitmq"]         = ["message queue", "amqp"],
      // Testing
      ["unit testing"]     = ["xunit", "nunit", "junit", "mstest", "pytest", "jasmine"],
      ["playwright"]       = ["pw"],
      // Data
      ["power bi"]         = ["powerbi", "power-bi", "ms bi"],
      // Methodology
      ["agile"]            = ["scrum", "kanban", "sprint planning"],
      ["microservices"]    = ["microservice", "distributed architecture", "service-oriented"],
      ["rest api"]         = ["restful", "restful api", "http api", "web api"],
      ["graphql"]          = ["gql", "graph ql"],
      ["git"]              = ["github", "gitlab", "bitbucket", "version control"],
    };

  public static SkillCoverageReport Map(
      JobExtractionResult jobExtraction,
      string resumeText,
      Dictionary<string, string[]>? dbEquivalences = null)
  {
    var resumeLower = (resumeText ?? string.Empty).ToLowerInvariant();
    var resumeLines = (resumeText ?? string.Empty).Split('\n');
    var items       = new List<SkillCoverageItem>();

    foreach (var skill in jobExtraction.AllSkills.Distinct(StringComparer.OrdinalIgnoreCase))
    {
      if (string.IsNullOrWhiteSpace(skill)) continue;
      items.Add(ClassifySkill(skill.Trim(), resumeLower, resumeLines, dbEquivalences));
    }

    return new SkillCoverageReport(items);
  }

  // ── Overload that accepts a flat skill list (used by legacy code path) ─
  public static SkillCoverageReport MapSkills(
      List<string> skills,
      string resumeText,
      Dictionary<string, string[]>? dbEquivalences = null)
  {
    var extraction = new JobExtractionResult(skills, [], [], [], [], [], [], []);
    return Map(extraction, resumeText, dbEquivalences);
  }

  // ─────────────────────────────────────────────────────────────────────
  private static SkillCoverageItem ClassifySkill(
      string skill,
      string resumeLower,
      string[] resumeLines,
      Dictionary<string, string[]>? dbEquivalences)
  {
    var skillLower = skill.ToLowerInvariant();

    // 1. Verbatim match
    if (resumeLower.Contains(skillLower))
    {
      var evidence = ExtractEvidenceLine(skill, resumeLower, resumeLines, verbatim: true);
      return new SkillCoverageItem(skill, "DIRECT", evidence);
    }

    // 2. Known alias match
    if (_aliases.TryGetValue(skill, out var aliases))
    {
      foreach (var alias in aliases)
      {
        if (resumeLower.Contains(alias.ToLowerInvariant()))
        {
          var evidence = ExtractEvidenceLine(alias, resumeLower, resumeLines, verbatim: true);
          return new SkillCoverageItem(
              skill, "DIRECT",
              $"Matched via alias '{alias}': {evidence}");
        }
      }
    }

    // 3. Reverse alias — job uses an alias of something in the resume
    foreach (var (canonical, aliasList) in _aliases)
    {
      if (aliasList.Any(a => a.Equals(skillLower, StringComparison.OrdinalIgnoreCase))
          && resumeLower.Contains(canonical.ToLowerInvariant()))
      {
        var evidence = ExtractEvidenceLine(canonical, resumeLower, resumeLines, verbatim: true);
        return new SkillCoverageItem(
            skill, "DIRECT",
            $"Matched via alias '{canonical}': {evidence}");
      }
    }

    // 4. DB equivalences (preferred) or static TransferabilityMap as fallback
    var matchedTerm = string.Empty;
    bool isTransferable;

    if (dbEquivalences is not null)
    {
      isTransferable = TryMatchEquivalences(skill, resumeLower, dbEquivalences, out matchedTerm);
    }
    else
    {
      isTransferable = TransferabilityMap.IsTransferable(skill, resumeLower, out matchedTerm);
    }

    if (isTransferable)
    {
      var evidence = ExtractEvidenceLine(matchedTerm, resumeLower, resumeLines, verbatim: true);
      return new SkillCoverageItem(
          skill, "PARTIAL",
          $"Transferable: '{matchedTerm}' in resume is a known equivalent. {evidence}".Trim());
    }

    // 5. Significant-word overlap (≥1 word, ≥4 chars found in resume)
    var words = Regex.Split(skillLower, @"[\s\-/\.]+")
                     .Where(w => w.Length >= 4)
                     .ToArray();

    if (words.Length > 0)
    {
      var hitWord = words.FirstOrDefault(w => resumeLower.Contains(w));
      if (hitWord is not null)
      {
        var evidence = ExtractEvidenceLine(hitWord, resumeLower, resumeLines, verbatim: false);
        return new SkillCoverageItem(
            skill, "PARTIAL",
            $"Related term '{hitWord}' found. {evidence}".Trim());
      }
    }

    // 6. GAP
    return new SkillCoverageItem(skill, "GAP", "Not found in resume or transferable equivalents.");
  }

  private static bool TryMatchEquivalences(
      string skill,
      string resumeLower,
      Dictionary<string, string[]> map,
      out string matchedTerm)
  {
    matchedTerm = string.Empty;
    if (!map.TryGetValue(skill.Trim(), out var equivalents)) return false;
    foreach (var equiv in equivalents)
    {
      if (resumeLower.Contains(equiv.ToLowerInvariant()))
      {
        matchedTerm = equiv;
        return true;
      }
    }
    return false;
  }

  // ─────────────────────────────────────────────────────────────────────
  /// <summary>
  /// Extracts the most relevant resume line that contains <paramref name="term"/>.
  /// Prefers bullet points. Truncates to 100 chars.
  /// </summary>
  private static string ExtractEvidenceLine(
      string term,
      string resumeLower,
      string[] resumeLines,
      bool verbatim)
  {
    var termLower = term.ToLowerInvariant();

    // Find lines containing the term (bullet lines preferred)
    var line = resumeLines
        .Select(l => l.Trim())
        .Where(l => l.Length > 10 &&
                    (verbatim
                        ? l.ToLowerInvariant().Contains(termLower)
                        : Regex.Split(termLower, @"[\s\-/\.]+")
                               .Where(w => w.Length >= 4)
                               .Any(w => l.ToLowerInvariant().Contains(w))))
        .OrderByDescending(l => IsBullet(l) ? 1 : 0)
        .FirstOrDefault();

    if (line is null) return string.Empty;

    // Strip bullet prefix
    var clean = Regex.Replace(line, @"^[•\-–Ø\*\u25a0]\s*", "").Trim();
    return clean.Length > 100 ? clean[..97] + "..." : clean;
  }

  private static bool IsBullet(string line) =>
    line.Length > 0 &&
    (line[0] is '-' or '•' or '*' || line[0] == '\u25a0' || line[0] == 'Ø');
}
