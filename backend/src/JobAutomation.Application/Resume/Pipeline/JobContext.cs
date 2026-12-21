namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// All job fields used by the pipeline. Passed through every step so each
/// pure function can use exactly what it needs.
/// </summary>
public record JobContext(
    string Title,
    string Company,
    string Description,
    string RolesAndResponsibilities,
    string RequiredSkills,
    string NiceToHaveSkills,
    string SeniorityLevel,
    string EmploymentType)
{
  /// <summary>
  /// Combines all text fields into one string for keyword extraction.
  /// RequiredSkills and RolesAndResponsibilities are weighted higher by repetition.
  /// </summary>
  public string CombinedText =>
    string.Join("\n\n",
      new[]
      {
        // High-signal sections repeated so keyword extractor finds them reliably
        RequiredSkills,
        RequiredSkills,
        RolesAndResponsibilities,
        RolesAndResponsibilities,
        NiceToHaveSkills,
        Description,
        Title,
        SeniorityLevel,
        EmploymentType,
      }
      .Where(s => !string.IsNullOrWhiteSpace(s)));



  /// <summary>
  /// Alternative weighted representation for keyword extraction tuning.
  /// Gives stronger influence to RequiredSkills and Responsibilities.
  /// </summary>
  public string WeightedText =>
      $"{RequiredSkills} {RequiredSkills} {RequiredSkills} " +
      $"{RolesAndResponsibilities} {RolesAndResponsibilities} " +
      $"{NiceToHaveSkills} {Description} {Title} {SeniorityLevel} {EmploymentType}";

  /// <summary>Builds from a raw Job entity (all fields already scraped).</summary>
  public static JobContext FromJob(Domain.Entities.Job job) => new(
      job.Title,
      job.Company,
      job.Description ?? string.Empty,
      job.RolesAndResponsibilities ?? string.Empty,
      job.RequiredSkills ?? string.Empty,
      job.NiceToHaveSkills ?? string.Empty,
      job.SeniorityLevel ?? string.Empty,
      job.EmploymentType ?? string.Empty);

  /// <summary>Builds from raw pasted text (user typed in the UI).</summary>
  public static JobContext FromRawText(string rawText) => new(
      string.Empty,
      string.Empty,
      rawText,
      string.Empty,
      string.Empty,
      string.Empty,
      string.Empty,
      string.Empty);
}


