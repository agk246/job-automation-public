namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Step 2 — Pure function. Compares extracted job keywords against resume text.
/// Returns matched skills, missing skills, and a quick match percentage.
/// </summary>
public static class ResumeSkillMatcher
{
  public static SkillMatchResult Match(
    KeywordExtractionResult keywords,
    string resumeText)
  {
    if (string.IsNullOrWhiteSpace(resumeText))
      return new SkillMatchResult([], keywords.TechKeywords, 0);

    var resumeLower = resumeText.ToLowerInvariant();

    var matched = keywords.TechKeywords
      .Where(k => resumeLower.Contains(k.ToLowerInvariant()))
      .ToList();

    var missing = keywords.TechKeywords
      .Except(matched, StringComparer.OrdinalIgnoreCase)
      .ToList();

    // Also check soft skills
    var matchedSoft = keywords.SoftKeywords
      .Where(k => resumeLower.Contains(k.ToLowerInvariant()))
      .ToList();

    var total = keywords.TechKeywords.Count + keywords.SoftKeywords.Count;
    var matchCount = matched.Count + matchedSoft.Count;
    var score = total == 0 ? 0 : (int)Math.Round((double)matchCount / total * 100);

    return new SkillMatchResult(matched, missing, score);
  }
}

public record SkillMatchResult(
  List<string> MatchedSkills,
  List<string> MissingSkills,
  int MatchScore);
