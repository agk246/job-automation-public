namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Scores and ranks extracted job skills by role-relevance and coverage quality.
///
/// Final score per skill = (RolePriority × 0.60) + (CoverageWeight × 0.40)
///
///   RolePriority  — how important the skill is for the detected role type (0–10)
///   CoverageWeight — DIRECT=1.0, PARTIAL=0.5, GAP=0.0 (normalised to 0–10)
///
/// Outputs a ranked list used to:
///   • Order skills in the SKILLS section (highest score first)
///   • Focus AI prompt attention on the most impactful gaps
///   • Drive the gap-assessment severity display in the UI
/// </summary>
public static class SkillPriorityScorer
{
  // ── Role priority tables (score 1–10) ────────────────────────────────
  // Higher = more critical for that role. Skills not listed default to 3.

  private static readonly Dictionary<string, int> BackendPriority =
    new(StringComparer.OrdinalIgnoreCase)
    {
      // Core languages
      ["C#"]          = 10, ["Java"]       = 10, ["Python"]     = 9,
      ["Go"]          = 8,  ["Kotlin"]      = 8,  ["TypeScript"] = 7,
      // Frameworks
      ["ASP.NET Core"] = 10, [".NET"]       = 10, ["Spring Boot"] = 10,
      ["Node.js"]      = 8,  ["Django"]     = 7,  ["FastAPI"]     = 7,
      // Architecture
      ["Microservices"] = 9, ["CQRS"]       = 8,  ["Event-Driven"] = 8,
      ["API Gateway"]   = 7, ["gRPC"]       = 7,  ["REST"]         = 9,
      // Databases
      ["SQL Server"]    = 9, ["PostgreSQL"]  = 9,  ["MySQL"]        = 8,
      ["MongoDB"]       = 7, ["Redis"]       = 7,
      // Cloud & DevOps
      ["Azure"]         = 9, ["AWS"]         = 9,  ["GCP"]          = 8,
      ["Docker"]        = 9, ["Kubernetes"]  = 8,  ["CI/CD"]        = 9,
      // Testing
      ["xUnit"]         = 7, ["NUnit"]       = 7,  ["Playwright"]   = 6,
    };

  private static readonly Dictionary<string, int> DataAnalystPriority =
    new(StringComparer.OrdinalIgnoreCase)
    {
      // Core data skills
      ["SQL"]           = 10, ["Python"]      = 9,  ["Excel"]        = 9,
      ["Power BI"]      = 10, ["Tableau"]     = 10, ["Looker"]       = 7,
      // Analysis
      ["Data Analysis"]  = 10, ["Data Cleaning"] = 9, ["Data Validation"] = 9,
      ["Statistical Analysis"] = 8, ["Reporting"] = 9,
      // Python data stack
      ["Pandas"]        = 9,  ["NumPy"]       = 7,  ["Matplotlib"]   = 6,
      ["Seaborn"]       = 5,  ["Scikit-learn"] = 6,
      // Databases
      ["PostgreSQL"]    = 8,  ["MySQL"]       = 8,  ["BigQuery"]     = 8,
      ["Snowflake"]     = 7,  ["Redshift"]    = 7,
      // BI & Reporting
      ["DAX"]           = 8,  ["Power Query"] = 8,  ["SSRS"]         = 6,
      ["SSIS"]          = 6,
    };

  private static readonly Dictionary<string, int> FrontendPriority =
    new(StringComparer.OrdinalIgnoreCase)
    {
      ["TypeScript"]    = 10, ["JavaScript"]  = 9,  ["HTML"]         = 8,
      ["CSS"]           = 8,  ["React"]       = 10, ["Angular"]      = 10,
      ["Vue"]           = 8,  ["Next.js"]     = 8,
      ["Tailwind"]      = 7,  ["SCSS"]        = 6,
      ["Jest"]          = 7,  ["Cypress"]     = 7,  ["Playwright"]   = 7,
      ["Webpack"]       = 5,  ["Vite"]        = 6,
    };

  // ── Public API ────────────────────────────────────────────────────────

  /// <summary>
  /// Ranks skills by combined role-priority + coverage score.
  /// Returns the list sorted highest-score first.
  /// </summary>
  public static List<RankedSkill> Rank(
      SkillCoverageReport coverage,
      RoleType role)
  {
    var priorityTable = role switch
    {
      RoleType.DataAnalyst => DataAnalystPriority,
      RoleType.Frontend    => FrontendPriority,
      _                    => BackendPriority,
    };

    return coverage.SkillCoverage
        .Select(item =>
        {
          var rolePriority    = priorityTable.TryGetValue(item.Skill, out var p) ? p : 3;
          var coverageWeight  = item.Coverage switch
          {
            "DIRECT"  => 10,
            "PARTIAL" => 5,
            _         => 0,   // GAP
          };

          // Weighted composite score (0–10 scale)
          var finalScore = Math.Round(rolePriority * 0.60 + coverageWeight * 0.40, 2);

          return new RankedSkill(
              item.Skill,
              item.Coverage,
              item.Evidence,
              rolePriority,
              coverageWeight / 10.0,
              finalScore);
        })
        .OrderByDescending(r => r.FinalScore)
        .ThenBy(r => r.Skill)
        .ToList();
  }

  /// <summary>
  /// Returns the top-N gap skills most critical for the role.
  /// Used to drive the "focus AI on these gaps" prompt section.
  /// </summary>
  public static List<string> TopPriorityGaps(
      SkillCoverageReport coverage,
      RoleType role,
      int take = 6)
  {
    return Rank(coverage, role)
        .Where(r => r.Coverage == "GAP")
        .Take(take)
        .Select(r => r.Skill)
        .ToList();
  }
}

public record RankedSkill(
    string Skill,
    string Coverage,      // "DIRECT" | "PARTIAL" | "GAP"
    string Evidence,
    int    RolePriority,  // 1–10 (role table lookup)
    double CoverageScore, // 0.0 | 0.5 | 1.0
    double FinalScore);   // weighted composite 0–10

/// <summary>Role type used by the priority scorer — mirrors the prompt builder's detection.</summary>
public enum RoleType { Backend, DataAnalyst, Frontend }
