using JobAutomation.Application.Resume.Pipeline;
using Xunit;

namespace JobAutomation.Tests.Resume;

public class ResumeFormatterTests
{
  // ── Helpers ────────────────────────────────────────────────────────────

  // Whitelist: only the listed skills are considered matched.
  // RemoveIrrelevantSkills keeps MatchedSkills + foundation skills.
  private static SkillMatchResult Match(string[] matched, string[]? missing = null) =>
      new([..matched], [..(missing ?? [])], matched.Length > 0 ? 80 : 0);

  private static SkillMatchResult NoMatch(params string[] missing) =>
      new([], [..missing], 0);

  private static SkillMatchResult FullMatch() =>
      new(["C#", "SQL", "Java", ".NET", "React", "Python"], [], 100);

  // ── Preamble stripping ─────────────────────────────────────────────────

  [Theory]
  [InlineData("Here is the rewritten resume:\n\nSUMMARY\nText")]
  [InlineData("Here's the rewritten resume\n\nSUMMARY\nText")]
  [InlineData("Certainly!\n\nSUMMARY\nText")]
  [InlineData("Tailored resume:\n\nSUMMARY\nText")]
  public void Format_StripsAIPreamble(string input)
  {
    var result = ResumeFormatter.Format(input, FullMatch());
    Assert.DoesNotContain("here", result.ResumeText, StringComparison.OrdinalIgnoreCase);
    Assert.DoesNotContain("certainly", result.ResumeText, StringComparison.OrdinalIgnoreCase);
    Assert.Contains("SUMMARY", result.ResumeText);
  }

  // ── Section header normalisation ───────────────────────────────────────

  [Theory]
  [InlineData("Professional Summary", "SUMMARY")]
  [InlineData("Profile",              "SUMMARY")]
  [InlineData("Work Experience",      "EXPERIENCE")]
  [InlineData("Employment History",   "EXPERIENCE")]
  [InlineData("Technical Skills",     "SKILLS")]
  [InlineData("Core Competencies",    "SKILLS")]
  [InlineData("Education Background", "EDUCATION")]
  public void Format_NormalisesKnownSectionHeaders(string alias, string expected)
  {
    var input  = $"{alias}\nSome content here";
    var result = ResumeFormatter.Format(input, FullMatch());
    Assert.Contains(expected, result.ResumeText);
    Assert.DoesNotContain(alias, result.ResumeText);
  }

  [Fact]
  public void Format_NormalisesMixedCaseHeadingsWithOptionalColons()
  {
    const string input = "  eXeCuTiVe SuMmArY :\r\nBuilt APIs.\r\nKEY SKILLS:\r\nC#, SQL";
    var result = ResumeFormatter.Format(input, FullMatch());
    Assert.Equal("SUMMARY\nBuilt APIs.\nSKILLS\nC#, SQL", result.ResumeText);
  }

  [Fact]
  public void Format_LeavesHeadingWordsInProseAndLabelsAlone()
  {
    const string input = "Profile: Developer\n• Technical Skills\nProject Title : Work Experience\nUpdated the Professional Summary.";
    var result = ResumeFormatter.Format(input, FullMatch());
    Assert.Equal(input, result.ResumeText);
  }

  [Fact]
  public void Format_PreservesProjectLabels_NotReplaced()
  {
    const string input = "Project Title : MyApp\nRole : Developer\nCompany : Acme";
    var result = ResumeFormatter.Format(input, FullMatch());
    Assert.Contains("Project Title", result.ResumeText);
    Assert.Contains("Role", result.ResumeText);
    Assert.Contains("Company", result.ResumeText);
  }

  // ── Duplication artefact fixes ─────────────────────────────────────────

  [Theory]
  [InlineData("Responsible for responsible for handling APIs", "responsible for responsible for")]
  [InlineData("Developed developed the payment module",        "developed developed")]
  [InlineData("Led led a team of five engineers",             "led led")]
  public void Format_FixesDuplicatedVerbs(string badLine, string duplicatePhrase)
  {
    var result = ResumeFormatter.Format(badLine, FullMatch());
    Assert.DoesNotContain(duplicatePhrase, result.ResumeText, StringComparison.OrdinalIgnoreCase);
  }

  // ── Gap skill removal ──────────────────────────────────────────────────

  [Fact]
  public void Format_RemovesUnmatchedSkillsFromSkillsSection()
  {
    const string input = """
      SUMMARY
      Strong developer.

      SKILLS
      Languages: C#, COBOL
      Frameworks: .NET, Delphi

      EXPERIENCE
      Built APIs with C#.
      """;

    // COBOL and Delphi are unmatched and not in any transferability/foundation map
    var result = ResumeFormatter.Format(input, Match(["C#", ".NET"], ["COBOL", "Delphi"]));

    var skillsSection = ExtractSection(result.ResumeText, "SKILLS", "EXPERIENCE");
    Assert.DoesNotContain("COBOL",  skillsSection, StringComparison.OrdinalIgnoreCase);
    Assert.DoesNotContain("Delphi", skillsSection, StringComparison.OrdinalIgnoreCase);
    Assert.Contains("C#",   skillsSection);
    Assert.Contains(".NET", skillsSection);
  }

  [Fact]
  public void Format_KeepsFoundationSkillsEvenWhenUnmatched()
  {
    const string input = """
      SKILLS
      Core: SQL, Git, Docker, Rust

      EXPERIENCE
      Work.
      """;

    // SQL, Git, Docker are foundation skills — kept even if not in MatchedSkills
    var result = ResumeFormatter.Format(input, Match([], ["Rust"]));

    var skillsSection = ExtractSection(result.ResumeText, "SKILLS", "EXPERIENCE");
    Assert.Contains("SQL",    skillsSection, StringComparison.OrdinalIgnoreCase);
    Assert.Contains("Docker", skillsSection, StringComparison.OrdinalIgnoreCase);
  }

  [Fact]
  public void Format_DoesNotRemoveSkillsFromExperienceNarrative()
  {
    const string input = """
      SKILLS
      Languages: C#, COBOL

      EXPERIENCE
      Maintained COBOL batch jobs for payroll processing.
      """;

    // COBOL is unmatched — removed from SKILLS but narrative in EXPERIENCE is untouched
    var result = ResumeFormatter.Format(input, Match(["C#"], ["COBOL"]));

    var skillsSection = ExtractSection(result.ResumeText, "SKILLS", "EXPERIENCE");
    Assert.DoesNotContain("COBOL", skillsSection, StringComparison.OrdinalIgnoreCase);
    Assert.Contains("COBOL", result.ResumeText); // still in EXPERIENCE
  }

  // ── Skill deduplication ────────────────────────────────────────────────

  [Fact]
  public void Format_DeduplicatesSkillsWithinSkillsSection()
  {
    const string input = """
      SKILLS
      Languages: C#, Java, C#, Python, Java
      Frameworks: .NET, React, .NET

      EXPERIENCE
      Developer.
      """;

    // All skills matched so none are stripped before dedup runs
    var result = ResumeFormatter.Format(input,
        Match(["C#", "Java", "Python", ".NET", "React"]));
    var skillsSection = ExtractSection(result.ResumeText, "SKILLS", "EXPERIENCE");

    Assert.Equal(1, CountOccurrences(skillsSection, "C#"));
    Assert.Equal(1, CountOccurrences(skillsSection, "Java"));
    Assert.Equal(1, CountOccurrences(skillsSection, ".NET"));
  }

  [Fact]
  public void Format_DeduplicatesAcrossLines()
  {
    const string input = """
      SKILLS
      Languages: C#, Java
      Core: Java, Python

      EXPERIENCE
      Developer.
      """;

    var result = ResumeFormatter.Format(input, Match(["C#", "Java", "Python"]));
    var skillsSection = ExtractSection(result.ResumeText, "SKILLS", "EXPERIENCE");
    Assert.Equal(1, CountOccurrences(skillsSection, "Java"));
  }

  // ── Empty / edge cases ─────────────────────────────────────────────────

  [Fact]
  public void Format_ReturnsEmpty_WhenInputIsEmpty()
  {
    var result = ResumeFormatter.Format(string.Empty, FullMatch());
    Assert.Empty(result.ResumeText);
    Assert.Empty(result.Suggestions);
  }

  [Fact]
  public void Format_ReturnsSuggestions_WhenMissingSkillsExist()
  {
    var result = ResumeFormatter.Format("SUMMARY\nDeveloper.", NoMatch("GraphQL", "Terraform"));
    Assert.Contains(result.Suggestions, s => s.Contains("GraphQL"));
    Assert.Contains(result.Suggestions, s => s.Contains("Terraform"));
  }

  [Fact]
  public void Format_ReturnsWellMatchedMessage_WhenNoMissingSkills()
  {
    var result = ResumeFormatter.Format("SUMMARY\nDeveloper.", FullMatch());
    Assert.Single(result.Suggestions);
    Assert.Contains("well-matched", result.Suggestions[0], StringComparison.OrdinalIgnoreCase);
  }

  // ── Helpers ───────────────────────────────────────────────────────────

  private static string ExtractSection(string text, string startHeader, string endHeader)
  {
    var lines  = text.Split('\n');
    var inside = false;
    var sb     = new System.Text.StringBuilder();
    foreach (var line in lines)
    {
      if (line.Trim().Equals(startHeader, StringComparison.OrdinalIgnoreCase)) { inside = true; continue; }
      if (inside && line.Trim().Equals(endHeader, StringComparison.OrdinalIgnoreCase)) break;
      if (inside) sb.AppendLine(line);
    }
    return sb.ToString();
  }

  private static int CountOccurrences(string text, string term) =>
      (text.Length - text.Replace(term, string.Empty, StringComparison.OrdinalIgnoreCase).Length)
      / term.Length;
}
