using System.Text;
using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Detects project-style resume format (common in Indian tech resumes) and splits the
/// document into a pre-project header (Summary + Skills) plus individual project blocks.
///
/// Supported project block anatomy:
///   Project #1:
///   Project Title : Focis (Aug 19 – Aug 20)
///   Role          : Team Member
///   Company       : Agility E services Pvt Limited  |  Client: ...
///   Project Outline :
///     <free-form description paragraph — must be preserved verbatim>
///   RESPONSIBILITIES / RESPONSIBILITIES-
///     <bullet list>
///   Technologies  : Oracle EBS, RestSharp, Jira
/// </summary>
public static class ResumeProjectParser
{
  // Matches "Project #1:" / "Project 1:" / "Project #1" at the start of a line
  private static readonly Regex ProjectStartRegex = new(
      @"^Project\s*#?\s*\d+\s*:?",
      RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled);

  // Section labels that end the outline paragraph
  private static readonly Regex OutlineHeaderRegex = new(
      @"^(Project\s+Outline|Project\s+Description|Outline)\s*:?\s*$",
      RegexOptions.IgnoreCase | RegexOptions.Compiled);

  private static readonly Regex TechLineRegex = new(
      @"^Technologies?\s*:",
      RegexOptions.IgnoreCase | RegexOptions.Compiled);

  private static readonly Regex ResponsibilitiesHeaderRegex = new(
      @"^RESPONSIBILITIES",
      RegexOptions.IgnoreCase | RegexOptions.Compiled);

  // ── Public API ────────────────────────────────────────────────────────

  // Detects standard EXPERIENCE section headings — project-style resumes don't have these.
  // If present, the resume is standard format even if it has a PROJECTS section.
  private static readonly Regex ExperienceSectionRx = new(
      @"^(EXPERIENCE|WORK\s+EXPERIENCE|PROFESSIONAL\s+EXPERIENCE|EMPLOYMENT\s+HISTORY|CAREER\s+HISTORY)\s*$",
      RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled);

  /// <summary>
  /// Returns null when the resume is not in project format.
  /// Project-style resumes: 2+ "Project #N:" markers AND no separate EXPERIENCE section.
  /// Resumes with an EXPERIENCE heading are standard bullet resumes, even if they also
  /// have a PROJECTS section — treating them as project-style drops the experience section.
  /// </summary>
  public static ParsedResume? TryParse(string resumeText)
  {
    var matches = ProjectStartRegex.Matches(resumeText);
    if (matches.Count < 2) return null; // need at least 2 project blocks

    // If the resume has a separate EXPERIENCE section it is NOT project-style —
    // project-style Indian resumes embed company info inside each project block.
    if (ExperienceSectionRx.IsMatch(resumeText)) return null;

    var preProject = resumeText[..matches[0].Index].TrimEnd();

    var projects = new List<ProjectBlock>();
    for (var i = 0; i < matches.Count; i++)
    {
      var start = matches[i].Index;
      var end   = i + 1 < matches.Count ? matches[i + 1].Index : resumeText.Length;
      var block = resumeText[start..end].TrimEnd();
      projects.Add(ParseBlock(i + 1, block));
    }

    // Detect any content after the last project (e.g. EDUCATION)
    var lastMatch   = matches[^1];
    var lastBlockEnd = resumeText.Length;
    var postProject  = string.Empty;

    // Look for EDUCATION / DECLARATION after all project blocks
    var eduPattern = new Regex(@"^(EDUCATION|DECLARATION|CERTIFICATIONS?|ACHIEVEMENTS?)\b",
        RegexOptions.IgnoreCase | RegexOptions.Multiline);
    var eduMatch = eduPattern.Match(resumeText, lastMatch.Index);
    if (eduMatch.Success)
    {
      // Find the last project's true end
      var lastProjectEnd = matches.Count > 1
          ? matches[^1].Index + (lastBlockEnd - matches[^1].Index)
          : resumeText.Length;

      // If education appears after the last project start, split there
      if (eduMatch.Index > matches[^1].Index)
      {
        var lastProject = projects[^1];
        var lastRaw     = lastProject.RawBlock;
        var cutOffset   = eduMatch.Index - matches[^1].Index;
        if (cutOffset > 0 && cutOffset < lastRaw.Length)
        {
          postProject = lastRaw[cutOffset..].TrimStart();
          projects[^1] = lastProject with { RawBlock = lastRaw[..cutOffset].TrimEnd() };
          // Re-parse the trimmed block to update outline/tech
          projects[^1] = ParseBlock(projects[^1].Index, projects[^1].RawBlock);
        }
      }
    }

    return new ParsedResume(preProject, projects, postProject);
  }

  private static readonly Regex RoleLineRegex = new(
      @"^(Role\s*:)\s*.+",
      RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled);

  /// <summary>
  /// Reconstructs the full resume text from the (possibly AI-translated) parts.
  /// Role, outline, responsibilities, and tech line are all replaced with AI output.
  /// </summary>
  public static string Reconstruct(
      string translatedHeader,
      List<ProjectBlock> origProjects,
      List<string> translatedOutlines,
      List<string> translatedResponsibilities,
      List<string> translatedTechLines,
      string postProjectContent,
      List<string>? translatedRoles = null)
  {
    var sb = new StringBuilder();
    sb.AppendLine(translatedHeader.TrimEnd());

    for (var i = 0; i < origProjects.Count; i++)
    {
      sb.AppendLine();
      var proj  = origProjects[i];

      var outline = i < translatedOutlines.Count && !string.IsNullOrWhiteSpace(translatedOutlines[i])
          ? translatedOutlines[i].Trim()
          : proj.Outline;

      var resp = i < translatedResponsibilities.Count && !string.IsNullOrWhiteSpace(translatedResponsibilities[i])
          ? translatedResponsibilities[i].Trim()
          : proj.ResponsibilitiesBlock.TrimEnd();

      var tech = i < translatedTechLines.Count && !string.IsNullOrWhiteSpace(translatedTechLines[i])
          ? translatedTechLines[i].Trim()
          : proj.TechLine;

      // Replace Role line in MetaHeader when AI returned an updated title
      var metaHeader = proj.MetaHeader.TrimEnd();
      if (translatedRoles is not null &&
          i < translatedRoles.Count &&
          !string.IsNullOrWhiteSpace(translatedRoles[i]))
      {
        var newRole = translatedRoles[i].Trim();
        metaHeader = RoleLineRegex.Replace(metaHeader, m => $"{m.Groups[1].Value} {newRole}");
      }

      sb.AppendLine(metaHeader);

      if (!string.IsNullOrWhiteSpace(outline))
      {
        sb.AppendLine();
        sb.AppendLine(outline);
      }

      // Responsibilities rendered once — from translated version only
      if (!string.IsNullOrWhiteSpace(resp))
      {
        sb.AppendLine();
        sb.AppendLine(NormalizeResponsibilities(resp));
      }

      if (!string.IsNullOrWhiteSpace(tech))
      {
        sb.AppendLine();
        sb.AppendLine(tech);
      }
    }

    if (!string.IsNullOrWhiteSpace(postProjectContent))
    {
      sb.AppendLine();
      sb.AppendLine(postProjectContent.TrimEnd());
    }

    return sb.ToString().TrimEnd();
  }

  // ── Bullet normaliser ─────────────────────────────────────────────────
  // Ensures every non-empty, non-header line in a responsibilities block
  // starts with "• ". Safe to call multiple times — already-bulleted lines
  // are left unchanged.
  private static readonly Regex AlreadyBullet =
      new(@"^[•Ø\-\*\u25a0\u2022]", RegexOptions.Compiled);

  private static string NormalizeResponsibilities(string block)
  {
    var lines = block.Split('\n');
    var sb    = new StringBuilder();

    foreach (var line in lines)
    {
      var trimmed = line.TrimEnd();
      if (string.IsNullOrWhiteSpace(trimmed))
      {
        sb.AppendLine();
        continue;
      }

      // Keep header lines (RESPONSIBILITIES, RESPONSIBILITIES-, etc.) as-is
      if (ResponsibilitiesHeaderRegex.IsMatch(trimmed))
      {
        sb.AppendLine(trimmed);
        continue;
      }

      // Prefix with bullet if not already bulleted
      if (AlreadyBullet.IsMatch(trimmed))
        sb.AppendLine(trimmed);
      else
        sb.AppendLine($"• {trimmed}");
    }

    return sb.ToString().TrimEnd();
  }

  // ── Private parsing helpers ───────────────────────────────────────────

  private static ProjectBlock ParseBlock(int index, string block)
  {
    var lines = block.Split('\n');

    var metaLines   = new List<string>();
    var outlineLines = new List<string>();
    var respLines   = new List<string>();
    var techLine    = string.Empty;

    var section = Section.Meta;

    foreach (var line in lines)
    {
      var trimmed = line.TrimEnd();

      if (TechLineRegex.IsMatch(trimmed))
      {
        techLine = trimmed;
        section  = Section.AfterTech;
        continue;
      }

      if (OutlineHeaderRegex.IsMatch(trimmed))
      {
        metaLines.Add(trimmed); // keep the "Project Outline :" label in meta header
        section = Section.Outline;
        continue;
      }

      if (ResponsibilitiesHeaderRegex.IsMatch(trimmed) && section == Section.Outline)
      {
        section = Section.Responsibilities;
      }

      switch (section)
      {
        case Section.Meta:
          metaLines.Add(trimmed);
          break;
        case Section.Outline:
          outlineLines.Add(trimmed);
          break;
        case Section.Responsibilities:
          respLines.Add(trimmed);
          break;
        // AfterTech lines are discarded (they belong to the next project detected by the caller)
      }
    }

    return new ProjectBlock(
        index,
        block,
        string.Join("\n", metaLines).TrimEnd(),
        string.Join("\n", outlineLines).Trim(),
        string.Join("\n", respLines).TrimEnd(),
        techLine);
  }

  private enum Section { Meta, Outline, Responsibilities, AfterTech }
}

// ── Data types ────────────────────────────────────────────────────────────

public record ParsedResume(
    string PreProjectContent,   // Summary + Skills (before first "Project #")
    List<ProjectBlock> Projects,
    string PostProjectContent); // Education / Declaration (after last project)

public record ProjectBlock(
    int Index,
    string RawBlock,             // full original text of this project
    string MetaHeader,           // Project #, Title, Role, Company, "Project Outline :" label
    string Outline,              // the free-form description paragraph
    string ResponsibilitiesBlock,// RESPONSIBILITIES section if present
    string TechLine)             // "Technologies : ..." line
{
  // Convenience: outline + responsibilities together for AI translation input
  public string TranslatableContent =>
      string.Join("\n\n", new[] { Outline, ResponsibilitiesBlock }
          .Where(s => !string.IsNullOrWhiteSpace(s)));
}
