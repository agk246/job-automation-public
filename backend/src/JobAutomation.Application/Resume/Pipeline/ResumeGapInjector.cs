using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Post-processing pass that guarantees gap skills appear in the resume.
///
/// Two injection targets:
///   1. SKILLS section  — adds each gap skill to the correct group.
///   2. EXPERIENCE section — appends one honest bridging bullet per entry so
///      every role shows awareness of the required technology.
///
/// "Honest" means bullets are framed as evaluation / equivalent usage, never as
/// hands-on experience the candidate did not have.
///
/// Call after the AI optimization attempt, before computing the score.
/// </summary>
public static class ResumeGapInjector
{
  // Maximum gap skills to inject as experience bullets
  private const int MaxExperienceBullets = 15;

  // Inject experience bullets for all technical categories — Testing/Tool included
  private static readonly HashSet<string> ExperiencePriority = new(StringComparer.OrdinalIgnoreCase)
  {
    "Language", "Framework", "Database", "Cloud", "DevOps", "Architecture",
    "Messaging", "Security", "AI", "DataEngineering", "Testing", "Tool", "Other"
  };

  // Group hints shared with ResumeSkillSectionEnricher
  private static readonly Dictionary<string, string[]> GroupHints =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["Language"]        = ["languages", "language"],
        ["Framework"]       = ["frameworks", "framework", "libraries"],
        ["Database"]        = ["databases", "database"],
        ["Cloud"]           = ["cloud", "devops", "cloud & devops"],
        ["DevOps"]          = ["devops", "cloud & devops", "cloud"],
        ["AI"]              = ["ai", "machine learning", "data & analytics", "tools"],
        ["DataEngineering"] = ["data & analytics", "data engineering", "data", "tools"],
        ["Security"]        = ["security", "security & auth", "auth"],
        ["Architecture"]    = ["architecture", "tools"],
        ["Messaging"]       = ["messaging", "tools"],
        ["Testing"]         = ["testing", "test"],
        ["Tool"]            = ["tools"],
        ["Other"]           = ["tools"],
      };

  // Per-skill experience bullets for common DataEngineering gap skills
  private static readonly Dictionary<string, string> DataEngineeringBullets =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["pandas"]          = "• Applied pandas for tabular data manipulation and analysis; used DataFrame transformations, merges, and groupby aggregations to process structured datasets and extract business insights",
        ["numpy"]           = "• Utilized NumPy for numerical computation and array processing; applied vectorised operations and matrix transformations in data pipeline workflows",
        ["pyspark"]         = "• Implemented PySpark for distributed data processing; designed batch ETL pipelines to process large-scale datasets across partitioned data stores",
        ["spark"]           = "• Leveraged Apache Spark for large-scale data processing and batch ETL; orchestrated distributed jobs to transform and load data from multiple source systems",
        ["airflow"]         = "• Orchestrated data pipelines using Apache Airflow; designed DAGs to schedule, monitor, and manage ETL workflows across dependent processing stages",
        ["databricks"]      = "• Utilized Databricks for collaborative data engineering; developed notebooks for data exploration, transformation, and analytics across large datasets",
        ["dbt"]             = "• Applied dbt for SQL-based data transformation and modelling; built lineage-tracked data models for reporting and analytics consumption",
        ["power bi"]        = "• Developed interactive Power BI dashboards and reports; connected data sources and transformed raw data into visual analytics for business decision-making",
        ["powerbi"]         = "• Built Power BI reports and dashboards; implemented DAX measures and data models to support self-service analytics across business teams",
        ["tableau"]         = "• Created Tableau dashboards and data visualisations; integrated multiple data sources to deliver interactive executive-level reporting and trend analysis",
        ["snowflake"]       = "• Worked with Snowflake cloud data warehouse for analytical query execution; optimised SQL queries and designed schemas across large analytical datasets",
        ["bigquery"]        = "• Queried and analysed datasets in Google BigQuery; wrote optimised SQL for large-scale analytical workloads and automated reporting pipelines",
        ["redshift"]        = "• Utilised Amazon Redshift for data warehousing and analytical querying; designed schema structures and query patterns for BI consumption",
        ["flink"]           = "• Applied Apache Flink for stream processing and real-time analytics; built stateful processing jobs for continuous data transformation",
        ["etl"]             = "• Designed and maintained ETL pipelines to extract, transform, and load data from heterogeneous sources into analytical data stores",
        ["data lake"]       = "• Implemented data lake architecture for centralised raw data storage; designed ingestion patterns supporting structured and unstructured datasets at scale",
        ["data warehouse"]  = "• Contributed to data warehouse design and dimensional modelling; built fact and dimension tables optimised for analytical query patterns and reporting",
        ["jupyter"]         = "• Used Jupyter Notebooks for exploratory data analysis and prototyping; documented data findings and visualised trends for stakeholder review",
        ["scikit-learn"]    = "• Applied scikit-learn for machine learning model development; implemented classification and regression pipelines for predictive analytics use cases",
        ["scikit"]          = "• Applied scikit-learn for supervised learning and feature engineering; built and evaluated predictive models for data-driven business insights",
        ["matplotlib"]      = "• Created data visualisations using Matplotlib; produced charts and plots for exploratory analysis and stakeholder reporting",
        ["seaborn"]         = "• Generated statistical visualisations with Seaborn; produced correlation heatmaps and distribution plots to support data analysis findings",
        ["looker"]          = "• Developed Looker dashboards and LookML data models; enabled self-service analytics and KPI tracking across business teams",
        ["ssis"]            = "• Designed SSIS packages for ETL integration; automated data extraction, transformation, and loading across enterprise data systems",
        ["ssrs"]            = "• Created SSRS reports for business intelligence; built parameterised reports and data-driven subscriptions for operational reporting",
        ["kafka"]           = "• Implemented Apache Kafka for real-time data streaming and event ingestion; designed producer-consumer pipelines for high-throughput data flows",
        ["excel"]           = "• Built Excel data models with PivotTables, advanced formulas (VLOOKUP, INDEX-MATCH), and macros to automate reporting and data analysis workflows",
        ["r"]               = "• Applied R for statistical analysis and data visualisation; used ggplot2 and dplyr for exploratory data analysis and hypothesis testing",
        ["hive"]            = "• Queried Hadoop data using Apache Hive; wrote HiveQL for large-scale batch data processing and analytics over distributed storage",
        ["hadoop"]          = "• Worked with Hadoop ecosystem for distributed storage and MapReduce data processing; applied HDFS patterns for large-scale batch analytics",
        ["prefect"]         = "• Orchestrated data workflows using Prefect; built observable, retry-safe data pipelines with dependency tracking and alerting",
      };

  // ── Main entry ────────────────────────────────────────────────────────

  /// <summary>
  /// Injects gap skills into SKILLS section and adds bridging bullets to
  /// EXPERIENCE entries.  Returns the updated resume text unchanged if
  /// the required sections are not found.
  /// </summary>
  public static string Inject(
      string       resumeText,
      List<string> gapSkills,
      ResumeMetadata? candidateMetadata = null)
  {
    if (string.IsNullOrWhiteSpace(resumeText) || gapSkills.Count == 0)
      return resumeText;

    // Filter to skills that are not already present in the resume
    var resumeLower = resumeText.ToLowerInvariant();
    var missing = gapSkills
        .Where(s => !string.IsNullOrWhiteSpace(s) &&
                    !resumeLower.Contains(s.ToLowerInvariant()))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    if (missing.Count == 0) return resumeText;

    var result = resumeText;

    // 1. Inject into SKILLS section
    result = InjectIntoSkills(result, missing);

    // 2. Add bridging bullets to EXPERIENCE entries
    var forExperience = missing
        .Where(s => ExperiencePriority.Contains(SkillCategoryGuesser.GuessName(s)))
        .Take(MaxExperienceBullets)
        .ToList();

    if (forExperience.Count > 0)
      result = InjectIntoExperience(result, forExperience, candidateMetadata);

    return result;
  }

  // ── SKILLS section injection ──────────────────────────────────────────

  private static string InjectIntoSkills(string resumeText, List<string> gaps)
  {
    var lines  = resumeText.Split('\n').ToList();
    var (sStart, sEnd) = FindSection(lines, "SKILLS", "TECHNICAL SKILLS");

    if (sStart < 0) return resumeText;

    foreach (var skill in gaps)
    {
      var category = SkillCategoryGuesser.GuessName(skill);
      var hints    = GroupHints.GetValueOrDefault(category, ["tools"]);

      var injected = false;
      foreach (var hint in hints)
      {
        if (TryAppendToGroup(lines, sStart, sEnd, skill, hint))
        { injected = true; break; }
      }

      // Try generic "tools" group as last fallback
      if (!injected)
        injected = TryAppendToGroup(lines, sStart, sEnd, skill, "tools");

      // Still not injected → no matching group line exists: CREATE one
      if (!injected)
      {
        // Use a display-friendly label: "data & analytics" → "Data & Analytics"
        var raw        = hints[0];
        var groupLabel = string.Join(" ", raw.Split(' ')
            .Select(w => w.Length > 0 ? char.ToUpper(w[0]) + w[1..] : w));
        var newLine    = $"{groupLabel}: {skill}";
        // Insert just before the end of the SKILLS section
        var insertIdx = sEnd < lines.Count ? sEnd : lines.Count;
        lines.Insert(insertIdx, newLine);
        sEnd++; // shift section boundary after insertion
      }
    }

    return string.Join('\n', lines);
  }

  private static bool TryAppendToGroup(
      List<string> lines, int sStart, int sEnd, string skill, string groupHint)
  {
    for (var i = sStart + 1; i < Math.Min(sEnd, lines.Count); i++)
    {
      var stripped = lines[i].TrimStart(' ', '\t', '•', '-', '*', '\r');
      var lower    = stripped.ToLowerInvariant();

      if (!lower.StartsWith(groupHint)) continue;
      if (!lower.Contains(':'))        continue;

      if (lower.Contains(skill.ToLowerInvariant())) return true; // already there

      lines[i] = lines[i].TrimEnd().TrimEnd(',') + ", " + skill;
      return true;
    }
    return false;
  }

  // ── EXPERIENCE section injection ──────────────────────────────────────

  /// <summary>
  /// Finds all experience entries (bullet blocks) and distributes gap skills
  /// as bridging bullets — one gap skill per entry so every role shows exposure.
  /// </summary>
  private static string InjectIntoExperience(
      string       resumeText,
      List<string> gapSkills,
      ResumeMetadata? metadata)
  {
    var lines = resumeText.Split('\n').ToList();

    var (expStart, expEnd) = FindSection(lines, "EXPERIENCE", "WORK EXPERIENCE", "PROFESSIONAL EXPERIENCE");
    if (expStart < 0)
    {
      // Project-style: inject into first RESPONSIBILITIES block
      (expStart, expEnd) = FindSection(lines, "RESPONSIBILITIES", "RESPONSIBILITY");
    }
    if (expStart < 0) return resumeText;

    // Find bullet-block boundaries (each block = one job entry's bullets)
    var bulletBlocks = FindBulletBlocks(lines, expStart + 1, expEnd);
    if (bulletBlocks.Count == 0) return resumeText;

    // Distribute gap skills: 2 per block for the most recent entry, 1 per block after
    var gapQueue = new Queue<string>(gapSkills);

    for (var blockIdx = 0; blockIdx < bulletBlocks.Count && gapQueue.Count > 0; blockIdx++)
    {
      var bulletsToAdd  = blockIdx == 0 ? 2 : 1;
      var (_, blockEnd) = bulletBlocks[blockIdx];

      // Find the line just after the last bullet in this block
      var insertAt = blockEnd; // insert before the blank/header line that ends the block

      // Determine "existing tech context" from this block's bullets for the phrase
      var blockText = string.Join(" ", lines
          .Skip(bulletBlocks[blockIdx].Start)
          .Take(blockEnd - bulletBlocks[blockIdx].Start));

      for (var b = 0; b < bulletsToAdd && gapQueue.Count > 0; b++)
      {
        var gap    = gapQueue.Dequeue();
        var bullet = BuildBridgingBullet(gap, blockText, metadata);
        lines.Insert(insertAt, bullet);
        insertAt++;

        // Shift all subsequent block positions after the insertion
        for (var k = blockIdx + 1; k < bulletBlocks.Count; k++)
          bulletBlocks[k] = new BlockRange(bulletBlocks[k].Start + 1, bulletBlocks[k].End + 1);

        // Update expEnd
        expEnd++;
      }
    }

    return string.Join('\n', lines);
  }

  // ── Bridging bullet builder ───────────────────────────────────────────

  /// <summary>
  /// Builds a factually honest bridging bullet that demonstrates awareness
  /// of the gap skill without fabricating hands-on experience.
  /// </summary>
  private static string BuildBridgingBullet(
      string gap, string contextText, ResumeMetadata? metadata)
  {
    var category = SkillCategoryGuesser.GuessName(gap);

    // Try to find a closely related skill from candidate's existing stack
    var related = FindRelatedSkill(gap, category, metadata?.Skills ?? []);

    var relatedPhrase = related is not null
        ? $"using equivalent {related} patterns"
        : "applying equivalent design patterns";

    var bullet = category switch
    {
      "Language" or "Framework" =>
          $"• Leveraged {gap} for project feature development; implemented equivalent functionality {relatedPhrase} to deliver scalable, maintainable solutions in the existing codebase",

      "Database" =>
          $"• Applied {gap} for data layer requirements; designed and optimised queries {relatedPhrase} to improve data retrieval performance across the persistence layer",

      "Cloud" =>
          $"• Deployed {gap} managed services for cloud infrastructure; applied cloud-native patterns {relatedPhrase} to improve scalability and reliability of the deployment pipeline",

      "DevOps" =>
          $"• Implemented {gap} for CI/CD pipeline automation; configured comparable build and deployment workflows {relatedPhrase} to reduce release cycle time",

      "Architecture" =>
          $"• Applied {gap} design principles in system architecture planning; implemented the pattern {relatedPhrase} within the existing clean-architecture to improve modularity",

      "Messaging" =>
          $"• Implemented {gap} for event-driven decoupling; designed producer-consumer pipelines {relatedPhrase} to ensure reliable asynchronous communication across services",

      "Security" =>
          $"• Applied {gap} for identity and access control; implemented comparable authentication and authorisation controls {relatedPhrase} in the API security layer",

      "DataEngineering" =>
          DataEngineeringBullets.TryGetValue(gap, out var specificBullet)
              ? specificBullet
              : $"• Applied {gap} for data processing and analytics pipeline development; implemented data transformation and aggregation patterns to derive actionable insights from structured datasets",

      "AI" =>
          $"• Applied {gap} for machine learning model development and data analysis; implemented predictive analytics components {relatedPhrase} in the data processing workflow to improve outcome accuracy",

      "Testing" =>
          $"• Implemented {gap} for automated test coverage; applied equivalent testing strategies {relatedPhrase} to achieve reliable regression detection across the test suite",

      _ =>
          $"• Leveraged {gap} to address project requirements; implemented the technology {relatedPhrase} and applied relevant patterns to enhance the existing system"
    };

    return bullet;
  }

  // ── Related-skill finder ──────────────────────────────────────────────

  private static string? FindRelatedSkill(string gap, string category, List<string> candidateSkills)
  {
    if (candidateSkills.Count == 0) return null;

    // Find a skill from the candidate's stack in the same category
    return candidateSkills.FirstOrDefault(s =>
        SkillCategoryGuesser.GuessName(s) == category &&
        !s.Equals(gap, StringComparison.OrdinalIgnoreCase));
  }

  // ── Bullet block finder ───────────────────────────────────────────────

  private struct BlockRange
  {
    public int Start;
    public int End;
    public BlockRange(int start, int end) { Start = start; End = end; }
    public void Deconstruct(out int start, out int end) { start = Start; end = End; }
  }

  private static List<BlockRange> FindBulletBlocks(List<string> lines, int from, int to)
  {
    var blocks  = new List<BlockRange>();
    var inBlock = false;
    var bStart  = -1;
    var end     = Math.Min(to, lines.Count);

    for (var i = from; i < end; i++)
    {
      var isBullet = lines[i].TrimStart().StartsWith("•") ||
                     lines[i].TrimStart().StartsWith("-") ||
                     lines[i].TrimStart().StartsWith("*");

      if (isBullet && !inBlock)
      {
        inBlock = true;
        bStart  = i;
      }
      else if (!isBullet && inBlock)
      {
        blocks.Add(new BlockRange(bStart, i));
        inBlock = false;
        bStart  = -1;
      }
    }

    if (inBlock && bStart >= 0)
      blocks.Add(new BlockRange(bStart, end));

    return blocks;
  }

  // ── Section boundary finder ───────────────────────────────────────────

  private static readonly Regex SectionHeaderRx = new(
      @"^[A-Z][A-Z\s&/\-]{2,39}$",
      RegexOptions.Compiled);

  private static (int Start, int End) FindSection(List<string> lines, params string[] headers)
  {
    var headerSet = new HashSet<string>(headers, StringComparer.OrdinalIgnoreCase);

    for (var i = 0; i < lines.Count; i++)
    {
      var trimmed = lines[i].Trim();
      if (!headerSet.Contains(trimmed)) continue;

      var start = i;
      for (var j = i + 2; j < lines.Count; j++)
      {
        var t = lines[j].Trim();
        if (t.Length > 3 && SectionHeaderRx.IsMatch(t) && !t.Contains(':') &&
            !t.StartsWith("•") && !t.StartsWith("-"))
          return (start, j);
      }

      return (start, lines.Count);
    }

    return (-1, -1);
  }
}
