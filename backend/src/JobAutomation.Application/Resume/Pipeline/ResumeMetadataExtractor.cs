using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Structured metadata parsed from the candidate's resume text.
/// Extracted before the AI call so every prompt has a concise CANDIDATE PROFILE block.
/// </summary>
public record ResumeMetadata(
    List<string> Skills,               // from SKILLS section
    List<string> JobTitles,            // all role titles found in EXPERIENCE
    string?      LatestJobTitle,       // most recent role
    int?         TotalYearsExperience, // estimated from date ranges
    string       SeniorityLevel,       // junior | mid | senior | lead | principal
    List<string> Domains);             // detected industry domains

/// <summary>
/// Fast, regex-based extraction of structured candidate profile from resume text.
/// No AI call — runs synchronously before the optimization prompt is built.
/// </summary>
public static class ResumeMetadataExtractor
{
  // ── Section header detection ──────────────────────────────────────────
  private static readonly Regex SectionHeaderRx = new(
      @"^(SKILLS?|TECHNICAL\s+SKILLS?|CORE\s+COMPETENCIES?|KEY\s+SKILLS?|" +
      @"EXPERIENCE|WORK\s+EXPERIENCE|PROFESSIONAL\s+EXPERIENCE|EMPLOYMENT\s+HISTORY|CAREER\s+HISTORY|" +
      @"EDUCATION|EDUCATIONAL?\s+QUALIFICATION|SUMMARY|PROFESSIONAL\s+SUMMARY|" +
      @"PROFILE|PROJECTS?|CERTIFICATIONS?|ACHIEVEMENTS?|LANGUAGES|INTERESTS?|HOBBIES|DECLARATION)\s*$",
      RegexOptions.IgnoreCase | RegexOptions.Multiline);

  // ── Date range for year estimation ───────────────────────────────────
  // Handles all common resume date formats:
  //   "2021 – 2023"  |  "June 2021 – July 2023"
  //   "Jun 2021 – Present"  |  "June 02 2023 - April 10 2026"
  //   "Aug 2024 – Present"
  // Month prefix and optional day are non-capturing; groups 1 and 2 = start/end year.
  private static readonly Regex DateRangeRx = new(
      @"\b(?:(?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)[a-z]*\.?\s*(?:\d{1,2}[,.\s]*)?)?" +
      @"((?:19|20)\d{2})\s*[-–—to]+\s*" +
      @"(?:(?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)[a-z]*\.?\s*(?:\d{1,2}[,.\s]*)?)?" +
      @"((?:19|20)\d{2}|present|current|now|till\s*date)",
      RegexOptions.IgnoreCase);

  // ── Job title patterns (line that starts a company/role block) ────────
  private static readonly Regex JobTitleRx = new(
      @"^\s*(?:role\s*[:–-]?\s*)?(?<title>" +
      @"(?:senior|lead|principal|staff|junior|associate|mid|sr\.?|jr\.?)?\s*" +
      @"(?:software|backend|frontend|full[-\s]?stack|data|cloud|devops|platform|" +
      @"mobile|embedded|qa|test|solutions?|systems?|site\s*reliability)?\s*" +
      @"(?:engineer|developer|architect|analyst|consultant|manager|specialist|" +
      @"lead|head|director|intern|trainee)(?:\s+[-–]\s*\w[\w\s]*)?)" +
      @"(?:\s*[|,/]\s*|\s*$)",
      RegexOptions.IgnoreCase | RegexOptions.Multiline);

  // ── Domain keywords ───────────────────────────────────────────────────
  private static readonly Dictionary<string, string> DomainHints =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["bank"]        = "Banking",
        ["finance"]     = "Finance",
        ["insurance"]   = "Insurance",
        ["health"]      = "Healthcare",
        ["hospital"]    = "Healthcare",
        ["pharma"]      = "Healthcare",
        ["retail"]      = "Retail / eCommerce",
        ["ecommerce"]   = "Retail / eCommerce",
        ["e-commerce"]  = "Retail / eCommerce",
        ["telecom"]     = "Telecom",
        ["telco"]       = "Telecom",
        ["logistics"]   = "Logistics",
        ["supply chain"]= "Logistics",
        ["saas"]        = "SaaS",
        ["cloud"]       = "Cloud / SaaS",
        ["government"]  = "Government / Public Sector",
        ["defence"]     = "Government / Public Sector",
        ["defense"]     = "Government / Public Sector",
        ["energy"]      = "Energy / Utilities",
        ["utilities"]   = "Energy / Utilities",
        ["education"]   = "EdTech",
        ["edtech"]      = "EdTech",
        ["media"]       = "Media / Entertainment",
        ["travel"]      = "Travel / Hospitality",
      };

  // ── Seniority signals ─────────────────────────────────────────────────
  private static readonly Regex SeniorRx   = new(@"\b(principal|staff|architect|lead|head)\b", RegexOptions.IgnoreCase);
  private static readonly Regex SrRx       = new(@"\b(senior|sr\.?)\b", RegexOptions.IgnoreCase);
  private static readonly Regex JuniorRx   = new(@"\b(junior|jr\.?|intern|trainee|fresher)\b", RegexOptions.IgnoreCase);

  // ─────────────────────────────────────────────────────────────────────

  public static ResumeMetadata Extract(string resumeText)
  {
    if (string.IsNullOrWhiteSpace(resumeText))
      return new ResumeMetadata([], [], null, null, "mid", []);

    var skills      = ExtractSkills(resumeText);
    var jobTitles   = ExtractJobTitles(resumeText);
    var years       = EstimateTotalYears(resumeText);
    var seniority   = DetectSeniority(resumeText, years);
    var domains     = DetectDomains(resumeText);

    return new ResumeMetadata(
        Skills:               skills,
        JobTitles:            jobTitles,
        LatestJobTitle:       jobTitles.FirstOrDefault(),
        TotalYearsExperience: years,
        SeniorityLevel:       seniority,
        Domains:              domains);
  }

  // ── Skills section parser ─────────────────────────────────────────────
  private static List<string> ExtractSkills(string text)
  {
    // Find the SKILLS section: everything between its header and the next header
    var sectionText = ExtractSection(text, "SKILLS", "TECHNICAL SKILLS");
    if (string.IsNullOrWhiteSpace(sectionText))
      sectionText = text; // fall back to full text if no explicit section

    // Reuse the JD keyword pattern from ResumeKeywordExtractor via a simple tech regex
    var techRx = new Regex(
        @"\b(c#|java|python|go|golang|rust|scala|kotlin|swift|php|ruby|typescript|javascript|" +
        @"asp\.?net(\s*core)?|\.net(\s*core)?|web\s*api|ef\s*core|entity\s*framework|blazor|" +
        @"spring(\s*boot)?|hibernate|jpa|django|flask|fastapi|pandas|numpy|pyspark|" +
        @"node(\.?js)?|express|nestjs|react|angular|vue|next\.?js|svelte|redux|" +
        @"sql\s*server|mysql|postgresql|oracle|sqlite|mongodb|redis|cassandra|dynamodb|cosmos\s*db|" +
        @"elasticsearch|neo4j|" +
        @"aws|azure|gcp|firebase|docker|kubernetes|k8s|terraform|ansible|helm|jenkins|" +
        @"github\s*actions|gitlab(\s*ci)?|ci\/?cd|argocd|" +
        @"prometheus|grafana|datadog|opentelemetry|kibana|elk|" +
        @"kafka|rabbitmq|azure\s*service\s*bus|sqs|" +
        @"rest|graphql|grpc|oauth2?|jwt|openid|sso|saml|owasp|" +
        @"machine\s*learning|deep\s*learning|llm|nlp|openai|langchain|semantic\s*kernel|rag|" +
        @"junit|pytest|selenium|playwright|cypress|xunit|nunit|jest|" +
        @"git|jira|confluence|postman|swagger|figma|" +
        @"power\s*bi|tableau|spark|airflow|dbt|snowflake|databricks|bigquery|etl)\b",
        RegexOptions.IgnoreCase);

    return techRx.Matches(sectionText)
        .Select(m => NormalizeSkill(m.Value.Trim()))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
  }

  // ── Job title extractor ───────────────────────────────────────────────
  private static List<string> ExtractJobTitles(string text)
  {
    // For project-style resumes also pick up "Role : <title>" lines
    var roleLabelRx = new Regex(@"^role\s*:\s*(.+)$", RegexOptions.IgnoreCase | RegexOptions.Multiline);
    var fromLabels  = roleLabelRx.Matches(text)
        .Select(m => m.Groups[1].Value.Trim())
        .Where(t => t.Length > 2 && t.Length < 80)
        .ToList();

    var fromPattern = JobTitleRx.Matches(text)
        .Select(m => m.Groups["title"].Value.Trim())
        .Where(t => t.Length > 2 && t.Length < 80)
        .ToList();

    return fromLabels
        .Concat(fromPattern)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Take(10)
        .ToList();
  }

  // ── Year estimator ────────────────────────────────────────────────────
  private static int? EstimateTotalYears(string text)
  {
    // First look for an explicit "X years of experience" claim in summary
    var claimRx = new Regex(@"(\d+)\+?\s*years?\s*(of\s*)?(experience|exp)", RegexOptions.IgnoreCase);
    var claim   = claimRx.Match(text);
    if (claim.Success && int.TryParse(claim.Groups[1].Value, out var claimed))
      return claimed;

    // Otherwise accumulate non-overlapping date ranges
    // Groups[1] = start year, Groups[2] = end year (month prefixes are non-capturing)
    var ranges = DateRangeRx.Matches(text)
        .Select(m =>
        {
          var startOk = int.TryParse(m.Groups[1].Value, out var s);
          var end     = m.Groups[2].Value.Trim().ToLowerInvariant();
          var endYear = end is "present" or "current" or "now" or "till date"
              ? DateTime.UtcNow.Year
              : int.TryParse(end, out var e) ? e : (int?)null;

          return ((int? Start, int? End))(
              startOk && endYear.HasValue ? (int?)s : null,
              startOk && endYear.HasValue ? endYear : null);
        })
        .Where(r => r.Start.HasValue && r.End.HasValue && r.End >= r.Start)
        .Select(r => (r.Start!.Value, r.End!.Value))
        .OrderBy(r => r.Item1)
        .ToList();

    if (ranges.Count == 0) return null;

    // Merge overlapping ranges, sum durations
    var merged    = new List<(int Start, int End)>();
    var (cs, ce)  = ranges[0];
    foreach (var (s, e) in ranges.Skip(1))
    {
      if (s <= ce + 1) ce = Math.Max(ce, e);
      else { merged.Add((cs, ce)); cs = s; ce = e; }
    }
    merged.Add((cs, ce));

    var total = merged.Sum(r => r.End - r.Start);
    return total > 0 ? total : null;
  }

  // ── Seniority detector ────────────────────────────────────────────────
  private static string DetectSeniority(string text, int? years)
  {
    if (SeniorRx.IsMatch(text)) return "lead";
    if (SrRx.IsMatch(text))     return "senior";
    if (JuniorRx.IsMatch(text)) return "junior";

    return years switch
    {
      >= 8 => "senior",
      >= 4 => "mid",
      >= 1 => "junior",
      _    => "mid"
    };
  }

  // ── Domain detector ───────────────────────────────────────────────────
  private static List<string> DetectDomains(string text)
  {
    var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var (hint, domain) in DomainHints)
    {
      if (Regex.IsMatch(text, $@"\b{Regex.Escape(hint)}\b", RegexOptions.IgnoreCase))
        found.Add(domain);
    }
    return [..found];
  }

  // ── Section extractor ─────────────────────────────────────────────────
  private static string ExtractSection(string text, params string[] headers)
  {
    foreach (var header in headers)
    {
      var headerRx = new Regex(
          $@"^{Regex.Escape(header)}\s*$",
          RegexOptions.IgnoreCase | RegexOptions.Multiline);

      var match = headerRx.Match(text);
      if (!match.Success) continue;

      var start = match.Index + match.Length;
      var next  = SectionHeaderRx.Match(text, start + 1);
      var end   = next.Success ? next.Index : text.Length;
      return text[start..end];
    }
    return string.Empty;
  }

  // ── Canonical casing for common skills ───────────────────────────────
  private static string NormalizeSkill(string raw) => raw.ToLowerInvariant() switch
  {
    "c#"           => "C#",
    ".net"         => ".NET",
    ".net core"    => ".NET",
    "asp.net"      => "ASP.NET Core",
    "asp.net core" => "ASP.NET Core",
    "ef core"      => "EF Core",
    "aws"          => "AWS",
    "gcp"          => "GCP",
    "k8s"          => "Kubernetes",
    "ci/cd"        => "CI/CD",
    "rest"         => "REST API",
    "jwt"          => "JWT",
    "sso"          => "SSO",
    "oauth2"       => "OAuth2",
    "oauth"        => "OAuth2",
    "llm"          => "LLM",
    "nlp"          => "NLP",
    "rag"          => "RAG",
    "etl"          => "ETL",
    "grpc"         => "gRPC",
    "elk"          => "ELK Stack",
    "sql"          => "SQL",
    _              => System.Globalization.CultureInfo.InvariantCulture
                          .TextInfo.ToTitleCase(raw.ToLowerInvariant())
  };
}
