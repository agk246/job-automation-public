using System.Text.RegularExpressions;
using JobAutomation.Application.Common.Interfaces;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Step 5 — Pure function. Cleans and structures the AI output.
///
/// Responsibilities:
///   1. Strip AI preamble commentary
///   2. Normalize section headings to ALL-CAPS canonical names
///   3. Remove irrelevant gap skills from the SKILLS section
///   4. Deduplicate skills within the SKILLS section
///   5. Fix common AI duplication artefacts in bullet text
/// </summary>
public static class ResumeFormatter
{
  // AI preamble patterns — stripped from the top of the output
  private static readonly string[] PreamblePatterns =
  [
    "here is the rewritten", "here's the rewritten", "here is the translated",
    "here's the translated", "below is the rewritten", "below is the translated",
    "certainly!", "sure,", "of course,",
    "i've rewritten", "i have rewritten", "rewritten resume:", "tailored resume:",
    "optimized resume:", "optimised resume:"
  ];

  // Section header aliases → canonical ALL-CAPS names
  private static readonly Dictionary<string, string> SectionAliases =
    new(StringComparer.OrdinalIgnoreCase)
    {
      ["professional summary"] = "SUMMARY",
      ["executive summary"]    = "SUMMARY",
      ["profile"]              = "SUMMARY",
      ["objective"]            = "SUMMARY",
      ["work experience"]      = "EXPERIENCE",
      ["employment history"]   = "EXPERIENCE",
      ["professional experience"] = "EXPERIENCE",
      ["technical skills"]     = "SKILLS",
      ["core competencies"]    = "SKILLS",
      ["key skills"]           = "SKILLS",
      ["education background"] = "EDUCATION",
      ["educational qualification"] = "EDUCATION",
    };

  // Project metadata labels must NEVER be aliased to section names
  private static readonly HashSet<string> ProjectLabels =
    new(StringComparer.OrdinalIgnoreCase)
    {
      "project title", "role", "company", "client", "project outline",
      "project description", "technologies", "responsibilities", "team size"
    };

  // ─────────────────────────────────────────────────────────────────────

  /// <summary>
  /// Scans the uploaded resume and returns its section headings in the order they appear.
  /// Used to build a dynamic OUTPUT FORMAT instruction so the AI preserves the exact headings.
  /// </summary>
  public static List<string> DetectSectionHeadings(string resumeText)
  {
    var headings = new List<string>();
    var seen     = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    foreach (var rawLine in resumeText.Split('\n'))
    {
      var line = rawLine.Trim();
      if (IsSectionHeading(line) && seen.Add(line))
        headings.Add(line);
    }

    return headings;
  }

  // Known section names used for Title Case detection (covers most resume styles)
  private static readonly HashSet<string> KnownSectionNames =
    new(StringComparer.OrdinalIgnoreCase)
    {
      "summary", "professional summary", "executive summary", "profile", "objective",
      "career objective", "about me",
      "experience", "work experience", "professional experience", "employment history",
      "career history", "work history",
      "skills", "technical skills", "core competencies", "key skills",
      "education", "education background", "educational qualification",
      "certifications", "certification", "achievements", "awards",
      "projects", "personal projects", "side projects",
      "declaration", "languages", "hobbies", "interests",
      "volunteer", "volunteer experience", "publications", "references",
    };

  private static bool IsSectionHeading(string line)
  {
    if (string.IsNullOrWhiteSpace(line)) return false;
    if (line.Length < 3 || line.Length > 55) return false;
    if (line[0] is '•' or '-' or '*' or '|') return false;
    var core = line.Trim().TrimEnd(':');
    if (ProjectLabels.Contains(core)) return false;
    // Not a skill/content line (those have commas, pipes, or mid-line colons)
    if (line.Contains(',') || line.Contains('|')) return false;
    var colonIdx = line.IndexOf(':');
    if (colonIdx >= 0 && colonIdx < line.Length - 1) return false;

    var letters = line.Where(char.IsLetter).ToArray();
    if (letters.Length < 2) return false;

    // ALL-CAPS headings (most common in tech resumes)
    if (letters.All(char.IsUpper)) return true;

    // Title Case / mixed-case — accept only if it's a known section name
    return KnownSectionNames.Contains(core);
  }

  // ─────────────────────────────────────────────────────────────────────

  public static FormattedResume Format(
      string aiOutput,
      SkillMatchResult coverage,
      SkillFlagsConfig? skillFlags = null,
      Dictionary<string, string[]>? dbEquivalences = null,
      IReadOnlyDictionary<string, string>? dbCategories = null,
      string? originalResumeText = null,
      HashSet<string>? domainSkills = null)
  {
    if (string.IsNullOrWhiteSpace(aiOutput))
      return new FormattedResume(string.Empty, []);

    // Extract every skill token the candidate originally had in their SKILLS section.
    // These are permanently protected — the formatter will never remove them.
    var originalSkills = ExtractSkillsFromSection(originalResumeText);

    var lines = aiOutput
      .Split('\n')
      .Select(l => l.TrimEnd())
      .ToList();

    // 1. Strip AI preamble lines
    while (lines.Count > 0 &&
           PreamblePatterns.Any(p => lines[0].ToLowerInvariant().Contains(p)))
      lines.RemoveAt(0);

    // 2. Match complete heading lines only, leaving project labels and prose intact.
    for (var i = 0; i < lines.Count; i++)
    {
      var heading = lines[i].Trim();
      if (heading.EndsWith(':'))
        heading = heading[..^1].TrimEnd();
      if (SectionAliases.TryGetValue(heading, out var canonical))
        lines[i] = canonical;
    }
    var resumeText = string.Join("\n", lines).Trim();

    // 3. Fix common AI duplication artefacts
    resumeText = FixDuplicationArtefacts(resumeText);

    // 4. Remove irrelevant gap skills from SKILLS section (original skills are always kept)
    resumeText = RemoveIrrelevantSkills(resumeText, coverage, skillFlags, dbEquivalences, dbCategories, originalSkills);

    // 5. Deduplicate skills within SKILLS section
    resumeText = DeduplicateSkillsSection(resumeText);

    var suggestions = coverage.MissingSkills.Count > 0
     ? coverage.MissingSkills.Select(s => $"Consider learning: {s}").ToList()
     : new List<string> { "Resume is well-matched for this role." };

    return new FormattedResume(resumeText, suggestions);
  }

  // ── 1. Fix repeated-phrase artefacts left by AI ───────────────────────
  private static string FixDuplicationArtefacts(string text)
  {
    // Common patterns produced by overzealous AI paraphrasing
    var fixes = new[]
    {
      ("Responsible for responsible for", "Responsible for"),
      ("Worked on working on",            "Worked on"),
      ("Developed developed",             "Developed"),
      ("Led led",                         "Led"),
      ("Designed designed",               "Designed"),
      ("Implemented implemented",         "Implemented"),
    };

    foreach (var (bad, good) in fixes)
      text = text.Replace(bad, good, StringComparison.OrdinalIgnoreCase);

    return text;
  }

  public static readonly HashSet<string> FoundationSkills =
  [
    "sql",
    "javascript",
    "typescript",
    "html",
    "css",
    "rest",
    "api",
    "microservices",
    "docker",
    "kubernetes",
    "git",
    "linux",
    "unix",
    "windows",
    "macos",
    "ubuntu",
    "debian",
    "centos",
    "rhel",
    "fedora",
    "json",
    "xml",
    "cloud",
    "ci/cd"
  ];

  private static bool IsFoundationSkill(string skill)
  {
    return FoundationSkills.Any(f =>
        skill.Contains(f, StringComparison.OrdinalIgnoreCase));
  }


  public static readonly HashSet<string> ComplementarySkills =
  [
    "react",
    "angular",
    "javascript",
    "typescript",
    "html",
    "css",
    "redux",
    "bootstrap",
    "material ui",
    "node.js",
    "express",
    "graphql",
    "rest",
    "microservices"
  ];

  private static bool IsComplementarySkill(string skill)
  {
    return ComplementarySkills
        .Any(s => skill.Contains(s, StringComparison.OrdinalIgnoreCase));
  }

  private static readonly HashSet<string> NonSkillsSectionNames =
    new(StringComparer.OrdinalIgnoreCase)
    {
      "experience", "work experience", "professional experience", "employment history",
      "career history", "work history",
      "education", "education background", "educational qualification",
      "certifications", "certification", "achievements", "awards",
      "projects", "personal projects", "side projects",
      "summary", "professional summary", "executive summary", "objective", "profile",
      "declaration", "hobbies", "interests", "volunteer", "publications", "references",
    };

  private static bool IsNonSkillsHeading(string line)
  {
    var core = line.Trim().TrimEnd(':');
    return NonSkillsSectionNames.Contains(core);
  }

  // Recognises the skills section by its heading, including common aliases
  private static bool IsSkillsHeading(string line)
  {
    var trimmed = line.Trim().TrimEnd(':');
    return trimmed.Equals("SKILLS", StringComparison.OrdinalIgnoreCase)
        || (SectionAliases.TryGetValue(trimmed, out var canonical)
            && canonical.Equals("SKILLS", StringComparison.OrdinalIgnoreCase));
  }

  // ── 2. Remove skills that are full gaps ──────────────────────────────
  private static string RemoveIrrelevantSkills(
    string resumeText,
    SkillMatchResult match,
    SkillFlagsConfig? skillFlags = null,
    Dictionary<string, string[]>? dbEquivalences = null,
    IReadOnlyDictionary<string, string>? dbCategories = null,
    HashSet<string>? originalSkills = null)
  {
    if (string.IsNullOrWhiteSpace(resumeText))
      return resumeText;

    var allJdSkills = match.MatchedSkills.Concat(match.MissingSkills).ToList();

    // Ecosystem membership: keeps cross-category related skills.
    // e.g. JD needs Spring Boot (Framework) → Java ecosystem activated
    //      → Kafka (Messaging), Maven (Tool) both survive because they share the ecosystem.
    var requiredEcosystems = TechEcosystemMap.GetRequiredEcosystems(allJdSkills);

    // Category membership: keeps same-category skills even outside the hardcoded ecosystem list.
    var requiredCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    if (dbCategories is not null)
    {
      foreach (var jdSkill in allJdSkills)
        if (dbCategories.TryGetValue(jdSkill, out var cat) && !string.IsNullOrWhiteSpace(cat))
          requiredCategories.Add(cat);
    }

    var lines = resumeText.Split('\n').ToList();
    var wasBlank = lines.Select(l => string.IsNullOrWhiteSpace(l)).ToArray();

    var inSkills = false;

    for (int i = 0; i < lines.Count; i++)
    {
      var line = lines[i].Trim();

      if (IsSkillsHeading(line))
      {
        inSkills = true;
        continue;
      }

      // exit SKILLS section on ALL-CAPS or known Title-Case section headings
      if (inSkills && line.Length > 0 && !IsSkillsHeading(line) &&
          (IsNonSkillsHeading(line) ||
           (line == line.ToUpperInvariant() && line.Length < 30 && line.All(c => char.IsLetter(c) || c == ' '))))
      {
        inSkills = false;
      }

      if (!inSkills)
        continue;

      var (prefix, skillsPart) = SplitSkillLine(lines[i]);

   

      var skills = Regex.Split(skillsPart, @"[,|•·]+")
    .Select(s => SkillGroupingNormalizer.Canonicalize(s.Trim()))
    .Where(s => s.Length > 0)
    .ToList();

      var equivMap = (dbEquivalences is not null && dbEquivalences.Count > 0)
          ? dbEquivalences
          : TransferabilityMap.Equivalences;

      var filtered = skills
    .Where(skill =>
        // Drop soft-skill tokens at both layers — SkillCategoryGuesser (semantic)
        // and SkillGroupingNormalizer (keyword rule) — so nothing slips through.
        SkillCategoryGuesser.Guess(skill) != SkillCategory.SoftSkill
        && SkillGroupingNormalizer.AssignGroup(skill) != SkillGroup.SoftSkill
    )
    .Where(skill =>

        // direct match to job
        match.MatchedSkills.Contains(skill, StringComparer.OrdinalIgnoreCase)

        // foundational engineering skills (hardcoded baseline OR DB-flagged)
        || IsFoundationSkill(skill)
        || (skillFlags is not null && skillFlags.FoundationSkills
              .Any(f => skill.Contains(f, StringComparison.OrdinalIgnoreCase)))

        // transferable equivalent technologies (DB when seeded, static as fallback)
        || equivMap
            .Any(x =>
                x.Key.Equals(skill, StringComparison.OrdinalIgnoreCase)
                || x.Value.Contains(skill, StringComparer.OrdinalIgnoreCase))

        // complementary stack skills (hardcoded baseline OR DB-flagged)
        || IsComplementarySkill(skill)
        || (skillFlags is not null && skillFlags.ComplementarySkills
              .Any(s => skill.Contains(s, StringComparison.OrdinalIgnoreCase)))

        // same tech ecosystem → always keep regardless of category
        // e.g. JD needs Spring Boot → Java ecosystem → Kafka, Maven, Hibernate all survive
        || TechEcosystemMap.BelongsToRequiredEcosystem(skill, requiredEcosystems)

        // same DB category as any required JD skill → keep (catches skills not in hardcoded map)
        || (requiredCategories.Count > 0
            && dbCategories is not null
            && dbCategories.TryGetValue(skill, out var skillCat)
            && !string.IsNullOrWhiteSpace(skillCat)
            && requiredCategories.Contains(skillCat))

        // candidate originally had this skill → always keep it, no conditions.
        // The candidate listed it deliberately; the optimizer's job is to ADD skills,
        // not remove ones the candidate already has.
        || (originalSkills?.Contains(skill) == true)
    )
    .ToList();

      if (filtered.Count == 0)
      {
        lines[i] = string.Empty;
        continue;
      }

      var separator = skillsPart.Contains('|') ? " | " : ", ";

      lines[i] = string.IsNullOrWhiteSpace(prefix)
          ? string.Join(separator, filtered)
          : $"{prefix}: {string.Join(separator, filtered)}";
    }

    // Preserve originally-blank lines (spacing); only drop lines cleared during filtering
    var result = new List<string>(lines.Count);
    for (var i = 0; i < lines.Count; i++)
      if (!string.IsNullOrWhiteSpace(lines[i]) || wasBlank[i])
        result.Add(lines[i]);
    return string.Join("\n", result);
  }
  // ── 3. Deduplicate skills within SKILLS section ───────────────────────
  /// <summary>
  /// Splits the SKILLS section into individual token words, deduplicates
  /// case-insensitively (keeping the first casing seen), then rebuilds the
  /// line so the same skill never appears twice.
  /// </summary>
  private static string DeduplicateSkillsSection(string resumeText)
  {
    var lines    = resumeText.Split('\n').ToList();
    var wasBlank = lines.Select(l => string.IsNullOrWhiteSpace(l)).ToArray();
    var inSkills = false;
    var seen     = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    for (var i = 0; i < lines.Count; i++)
    {
      var trimmed = lines[i].Trim();

      if (IsSkillsHeading(trimmed))
      {
        inSkills = true;
        seen.Clear();
        continue;
      }

      if (inSkills && trimmed.Length > 0 &&
          (IsNonSkillsHeading(trimmed) ||
           (trimmed == trimmed.ToUpperInvariant() && trimmed.Length < 30 && trimmed.All(c => char.IsLetter(c) || c == ' '))))
        inSkills = false;

      if (!inSkills) continue;

      // Skills lines may be: "Languages: C#, Java, Python"
      // or bare comma lists: "C#, Java, Python"
      // or pipe-separated:   "C# | Java | Python"
      var (prefix, skillsPart) = SplitSkillLine(trimmed);

      var tokens = Regex.Split(skillsPart, @"[,|•·]+")
                        .Select(s => s.Trim())
                        .Where(s => s.Length > 0)
                        .ToList();

      var unique  = tokens.Where(t => seen.Add(t)).ToList();
      if (unique.Count == 0) { lines[i] = string.Empty; continue; }

      // Reconstruct with original separator style
      var sep = skillsPart.Contains('|') ? " | " : ", ";
      lines[i] = string.IsNullOrWhiteSpace(prefix)
          ? string.Join(sep, unique)
          : $"{prefix}: {string.Join(sep, unique)}";
    }

    // Preserve originally-blank lines (spacing); only drop lines cleared during dedup
    var result = new List<string>(lines.Count);
    for (var i = 0; i < lines.Count; i++)
      if (!string.IsNullOrWhiteSpace(lines[i]) || wasBlank[i])
        result.Add(lines[i]);
    return string.Join("\n", result);
  }

  /// <summary>
  /// Extracts every individual skill token from the SKILLS section of the given resume text.
  /// Used to build the protected-skills set so the formatter never removes a skill the
  /// candidate originally listed, regardless of JD match or ecosystem membership.
  /// </summary>
  private static HashSet<string> ExtractSkillsFromSection(string? resumeText)
  {
    var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    if (string.IsNullOrWhiteSpace(resumeText)) return result;

    var inSkills = false;
    foreach (var rawLine in resumeText.Split('\n'))
    {
      var line = rawLine.Trim();

      if (IsSkillsHeading(line))  { inSkills = true;  continue; }
      if (inSkills && line.Length > 0 &&
          (IsNonSkillsHeading(line) ||
           (line == line.ToUpperInvariant() && line.Length < 30 && line.All(c => char.IsLetter(c) || c == ' '))))
      {
        inSkills = false;
      }

      if (!inSkills || string.IsNullOrWhiteSpace(line)) continue;

      var (_, skillsPart) = SplitSkillLine(line);
      foreach (var token in Regex.Split(skillsPart, @"[,|•·]+")
                                  .Select(t => t.Trim())
                                  .Where(t => t.Length > 1))
        result.Add(token);
    }

    return result;
  }

  private static (string Prefix, string Skills) SplitSkillLine(string line)
  {
    var colonIdx = line.IndexOf(':');
    if (colonIdx > 0 && colonIdx < 30)
      return (line[..colonIdx].Trim(), line[(colonIdx + 1)..].Trim());
    return (string.Empty, line);
  }
}

public record FormattedResume(string ResumeText, List<string> Suggestions);
