namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Post-processing pass: injects eligible missing skills into the SKILLS section of
/// the tailored resume so they register as DIRECT matches in ATS scoring.
///
/// "Eligible" = skills the candidate already has a genuine basis for (DIRECT or PARTIAL
/// in the pre-AI coverage of the original resume).  We never fabricate new skills.
///
/// Call after every AI optimization attempt, before computing the score.
/// </summary>
public static class ResumeSkillSectionEnricher
{
  // Category → ordered list of group-label prefixes to try (all lowercase)
  private static readonly Dictionary<string, string[]> _groupHints =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["Language"]        = ["languages", "language"],
        ["Framework"]       = ["frameworks", "framework"],
        ["Database"]        = ["databases", "database"],
        ["Cloud"]           = ["cloud", "devops"],
        ["DevOps"]          = ["cloud", "devops"],
        ["AI"]              = ["ai", "tools"],
        ["DataEngineering"] = ["data", "tools"],
        ["Security"]        = ["security", "auth"],
        ["Architecture"]    = ["tools", "architecture"],
        ["Messaging"]       = ["tools", "messaging"],
        ["Testing"]         = ["testing", "test"],
        ["Tool"]            = ["tools"],
        ["Other"]           = ["tools"],
      };

  public static string Enrich(string resumeText, List<string> eligibleSkills)
  {
    if (string.IsNullOrWhiteSpace(resumeText) || eligibleSkills.Count == 0)
      return resumeText;

    var resumeLower = resumeText.ToLowerInvariant();
    var missing = eligibleSkills
        .Where(s => !string.IsNullOrWhiteSpace(s) &&
                    !resumeLower.Contains(s.ToLowerInvariant()))
        .ToList();

    if (missing.Count == 0) return resumeText;

    var lines = resumeText.Split('\n').ToList();
    var (sStart, sEnd) = FindSkillsSection(lines);
    if (sStart < 0) return resumeText; // no SKILLS section — leave untouched

    foreach (var skill in missing)
    {
      var category = SkillCategoryGuesser.GuessName(skill);
      var hints    = _groupHints.GetValueOrDefault(category, ["tools"]);

      bool injected = false;
      foreach (var hint in hints)
      {
        if (TryAppend(lines, sStart, sEnd, skill, hint))
        { injected = true; break; }
      }

      // Last resort: append to any "Tools" group
      if (!injected)
        injected = TryAppend(lines, sStart, sEnd, skill, "tools");

      // Still missing → create a new group line rather than silently dropping the skill
      if (!injected)
      {
        var groupLabel = hints[0];
        var newLine    = $"{char.ToUpper(groupLabel[0])}{groupLabel[1..]}: {skill}";
        var insertIdx  = sEnd < lines.Count ? sEnd : lines.Count;
        lines.Insert(insertIdx, newLine);
        sEnd++;
      }
    }

    return string.Join('\n', lines);
  }

  // ── Helpers ──────────────────────────────────────────────────────────────

  private static (int Start, int End) FindSkillsSection(List<string> lines)
  {
    int start = -1;
    for (int i = 0; i < lines.Count; i++)
    {
      var t = lines[i].Trim().ToUpperInvariant();
      if (start < 0 &&
          (t is "SKILLS" or "TECHNICAL SKILLS" || t.StartsWith("SKILLS ") || t.StartsWith("SKILL ")))
      {
        start = i;
        continue;
      }

      if (start >= 0 && i > start + 1)
      {
        // All-caps heading (≤ 40 chars, no colon, not a bullet) ends the section
        if (t.Length > 0 && t == t.ToUpperInvariant() && t.Length <= 40 &&
            !t.StartsWith("•") && !t.StartsWith("-") && !t.Contains(':'))
          return (start, i);
      }
    }
    return start >= 0 ? (start, lines.Count) : (-1, -1);
  }

  private static bool TryAppend(
      List<string> lines, int sStart, int sEnd, string skill, string groupHint)
  {
    for (int i = sStart + 1; i < Math.Min(sEnd, lines.Count); i++)
    {
      // Strip leading bullet/whitespace before checking
      var stripped = lines[i].TrimStart(' ', '\t', '•', '-', '*', '\r');
      var lower    = stripped.ToLowerInvariant();

      if (!lower.StartsWith(groupHint))   continue;
      if (!lower.Contains(':'))           continue; // must be a "Group: values" line

      if (lower.Contains(skill.ToLowerInvariant())) return true; // already present

      lines[i] = lines[i].TrimEnd().TrimEnd(',') + ", " + skill;
      return true;
    }
    return false;
  }
}
