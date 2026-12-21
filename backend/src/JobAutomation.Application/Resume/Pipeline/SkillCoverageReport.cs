namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Step 2 output — per-skill classification with evidence string.
/// Coverage: DIRECT | PARTIAL | GAP
///
/// DIRECT  — skill found verbatim or via known alias in resume
/// PARTIAL — transferable equivalent or keyword overlap found
/// GAP     — no trace of the skill or any equivalent
/// </summary>
public record SkillCoverageItem(
    string Skill,
    string Coverage,  // "DIRECT" | "PARTIAL" | "GAP"
    string Evidence,
    string MatchType = "");  // "" | "semantic"

/// <summary>Full Step 2 output — list of per-skill coverage items.</summary>
public record SkillCoverageReport(List<SkillCoverageItem> SkillCoverage)
{
  public List<string> Direct  =>
    SkillCoverage.Where(s => s.Coverage == "DIRECT").Select(s => s.Skill).ToList();

  public List<string> Partial =>
    SkillCoverage.Where(s => s.Coverage == "PARTIAL").Select(s => s.Skill).ToList();

  public List<string> Gaps =>
    SkillCoverage.Where(s => s.Coverage == "GAP").Select(s => s.Skill).ToList();
}
