namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Application-layer DTO for a role optimization profile.
/// Passed to ResumePromptBuilder.BuildForRole to inject role-specific
/// priority skills and boost words into the AI prompt.
/// </summary>
public record RoleProfileDto(
    string       RoleKey,
    string       DisplayName,
    List<string> PrioritySkills,
    List<string> BoostWords,
    bool         IsActive     = true,
    int          DisplayOrder = 0)
{
  /// <summary>Formats priority skills as a comma-separated inline list.</summary>
  public string PrioritySkillsLine =>
      PrioritySkills.Count > 0
          ? string.Join(", ", PrioritySkills)
          : string.Empty;

  /// <summary>Formats boost words as a comma-separated inline list.</summary>
  public string BoostWordsLine =>
      BoostWords.Count > 0
          ? string.Join(", ", BoostWords)
          : string.Empty;
}
