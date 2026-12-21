namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Pre/post-processing pass that:
///   1. Moves skills that are in the wrong group to the correct one
///      (e.g. "Hibernate" under Databases → moved to Frameworks).
///   2. Removes empty group lines that result from moving all their skills.
///   3. Reorders the SKILLS section so standard groups appear in the canonical order.
///
/// Uses SkillCategoryGuesser for classification — "Other" skills are left in place.
/// Applied BEFORE the AI sees the resume (cleaner context) and AFTER AI output (fix AI mistakes).
/// </summary>
public static class SkillSectionNormalizer
{
  // Canonical group display name for each category
  private static readonly Dictionary<string, string> _categoryToGroup =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["Language"]        = "Languages",
        ["Framework"]       = "Frameworks",
        ["Database"]        = "Databases",
        ["Cloud"]           = "Cloud & DevOps",
        ["DevOps"]          = "Cloud & DevOps",
        ["AI"]              = "AI & ML",
        ["DataEngineering"] = "Data Engineering",
        ["Automation"]      = "Automation",
        ["Security"]        = "Security & Auth",
        ["Testing"]         = "Testing",
        ["Tool"]            = "Tools",
        ["Architecture"]    = "Frameworks",  // REST, Microservices feel natural under Frameworks
        ["Messaging"]       = "Messaging & Streaming",
        ["OperatingSystem"] = "Operating Systems",
        ["SoftSkill"]       = null!,         // soft skills → dropped (no valid target)
        // "Other" → keep where it is (no entry = no move)
      };

  // Which categories are ACCEPTABLE in each group (no move needed)
  private static readonly Dictionary<string, HashSet<string>> _groupAccepts =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["languages"]             = new(StringComparer.OrdinalIgnoreCase) { "Language" },
        ["language"]              = new(StringComparer.OrdinalIgnoreCase) { "Language" },
        ["frameworks"]            = new(StringComparer.OrdinalIgnoreCase) { "Framework", "Architecture" },
        ["framework"]             = new(StringComparer.OrdinalIgnoreCase) { "Framework", "Architecture" },
        ["databases"]             = new(StringComparer.OrdinalIgnoreCase) { "Database" },
        ["database"]              = new(StringComparer.OrdinalIgnoreCase) { "Database" },
        ["cloud & devops"]        = new(StringComparer.OrdinalIgnoreCase) { "Cloud", "DevOps", "Tool" },
        ["cloud and devops"]      = new(StringComparer.OrdinalIgnoreCase) { "Cloud", "DevOps", "Tool" },
        ["cloud"]                 = new(StringComparer.OrdinalIgnoreCase) { "Cloud", "DevOps" },
        ["devops"]                = new(StringComparer.OrdinalIgnoreCase) { "DevOps", "Cloud" },
        ["observability"]         = new(StringComparer.OrdinalIgnoreCase) { "DevOps", "Cloud", "Tool" },
        ["ai & ml"]               = new(StringComparer.OrdinalIgnoreCase) { "AI" },
        ["ai/ml"]                 = new(StringComparer.OrdinalIgnoreCase) { "AI" },
        ["ai"]                    = new(StringComparer.OrdinalIgnoreCase) { "AI" },
        ["machine learning"]      = new(StringComparer.OrdinalIgnoreCase) { "AI" },
        ["data engineering"]      = new(StringComparer.OrdinalIgnoreCase) { "DataEngineering" },
        ["data & analytics"]      = new(StringComparer.OrdinalIgnoreCase) { "DataEngineering", "AI" },
        ["automation"]            = new(StringComparer.OrdinalIgnoreCase) { "Automation", "Tool", "DevOps" },
        ["security & auth"]       = new(StringComparer.OrdinalIgnoreCase) { "Security" },
        ["security"]              = new(StringComparer.OrdinalIgnoreCase) { "Security" },
        ["testing"]               = new(StringComparer.OrdinalIgnoreCase) { "Testing" },
        ["tools"]                 = new(StringComparer.OrdinalIgnoreCase) { "Tool", "Architecture", "Other" },
        ["tool"]                  = new(StringComparer.OrdinalIgnoreCase) { "Tool", "Architecture", "Other" },
        ["messaging & streaming"] = new(StringComparer.OrdinalIgnoreCase) { "Messaging" },
        ["messaging"]             = new(StringComparer.OrdinalIgnoreCase) { "Messaging" },
        ["operating systems"]     = new(StringComparer.OrdinalIgnoreCase) { "OperatingSystem", "Tool" },
        ["os & infrastructure"]   = new(StringComparer.OrdinalIgnoreCase) { "OperatingSystem", "Tool", "DevOps" },
      };

  // Canonical section order (lower = earlier)
  private static readonly Dictionary<string, int> _groupOrder =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["languages"]             = 1,
        ["language"]              = 1,
        ["frameworks"]            = 2,
        ["framework"]             = 2,
        ["databases"]             = 3,
        ["database"]              = 3,
        ["cloud & devops"]        = 4,
        ["cloud and devops"]      = 4,
        ["ai & ml"]               = 5,
        ["ai/ml"]                 = 5,
        ["machine learning"]      = 5,
        ["data engineering"]      = 6,
        ["data & analytics"]      = 6,
        ["automation"]            = 7,
        ["security & auth"]       = 8,
        ["security"]              = 8,
        ["testing"]               = 9,
        ["messaging & streaming"] = 10,
        ["messaging"]             = 10,
        ["tools"]                 = 11,
        ["tool"]                  = 11,
        ["operating systems"]     = 12,
        ["os & infrastructure"]   = 12,
      };

  // Soft-skill words that must not appear as skill tokens in any group.
  // These are caught BOTH here (normalizer) and in RemoveIrrelevantSkills (formatter).
  private static readonly HashSet<string> _softWords =
      new(StringComparer.OrdinalIgnoreCase)
      {
        "communication", "verbal", "written", "manage", "management",
        "collaboration", "collaborate", "teamwork", "presentation",
        "mentor", "mentoring", "mentorship", "autonomously", "autonomy",
        "deliver", "interpersonal", "stakeholder", "leadership skills",
        "cross-functional", "self-starter", "proactive", "organized",
        "detail-oriented", "team player", "problem-solving", "analytical",
        "strategic", "planning", "ownership", "critical thinking",
        "time management", "fast-paced", "independently", "fast learner",
        "leadership", "operate", "skills", "excellent",
        "work ethic", "adaptability", "initiative", "attention to detail",
        "multitask", "self-motivated", "work independently",
        "troubleshoot", "troubleshooting", "terminal services",
        "remotetools", "terminalservices", "jardeployments",
      };

  // Generic non-skill terms that add no ATS value
  private static readonly HashSet<string> _genericTerms =
      new(StringComparer.OrdinalIgnoreCase)
      {
        "logging", "metrics", "version control", "debugging", "monitoring",
        "best practices", "documentation", "agile methodology", "waterfall",
        "sdlc", "jsonb", "clob", "blob", "varchar", "nvarchar",
        "relationaldatabases", "relational databases", "relational database design",
        "query optimization", "source code management", "object-oriented design",
        "cloud-native applications", "load balancing", "production troubleshooting",
        "responsive web design", "multi-threaded client/server architecture",
        "api authentication and authorization", "secure software development",
        "agile/scrum", "sprint planning", "code reviews", "on-call production support",
        "cross-functional collaboration",
        "orm",                            // too generic — use Hibernate / JPA / EF Core
        "ai frameworks", "ai tools",      // too vague — use LangChain / PyTorch / etc.
        "ai/ml frameworks",
      };

  // Canonical name map: normalises camelCase/spacing/prefix variants → standard name
  private static readonly Dictionary<string, string> _canonicalNames =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["springboot"]           = "Spring Boot",
        ["sqlserver"]            = "SQL Server",
        ["mssqlserver"]          = "SQL Server",
        ["amazon s3"]            = "S3",
        ["amazon ec2"]           = "EC2",
        ["amazon rds"]           = "RDS",
        ["amazon eks"]           = "EKS",
        ["amazon ecs"]           = "ECS",
        ["amazon sqs"]           = "SQS",
        ["amazon sns"]           = "SNS",
        ["amazon dynamodb"]      = "DynamoDB",
        ["amazon cloudwatch"]    = "CloudWatch",
        ["amazon lambda"]        = "Lambda",
        ["amazon cloudformation"]= "CloudFormation",
        ["azure devops"]         = "Azure DevOps",
        ["azuredevops"]          = "Azure DevOps",
        ["gitlab ci"]            = "GitLab CI",
        ["githubactions"]        = "GitHub Actions",
        ["github actions"]       = "GitHub Actions",
        ["java8"]                = "Java",
        ["java 8"]               = "Java",
        ["java11"]               = "Java",
        ["java 11"]              = "Java",
        ["java17"]               = "Java",
        ["java 17"]              = "Java",
        ["linux/unix"]           = "Linux/Unix",
        ["unix/linux"]           = "Linux/Unix",
        ["next"]                 = "Next.js",
        ["nextjs"]               = "Next.js",
        ["nodejs"]               = "Node.js",
        ["reactjs"]              = "React",
        ["angularjs"]            = "Angular",
        ["vuejs"]                = "Vue",
        ["apigateway"]                  = "API Gateway",
        ["kubernetes (k8s)"]           = "Kubernetes",
        ["k8s"]                        = "Kubernetes",
        ["ci/cd pipelines"]            = "CI/CD",
        ["ci-cd"]                      = "CI/CD",
        ["restful apis"]               = "REST API",
        ["restful api"]                = "REST API",
        ["awslambda"]                  = "Lambda",
        ["aws lambda"]                 = "Lambda",
        ["amazon redshift"]            = "Redshift",
        ["large language models"]      = "Large Language Models",
        ["large language models (llms)"] = "Large Language Models",
        ["llms"]                       = "Large Language Models",
        ["gen ai"]                     = "Generative AI",
        ["generative ai"]              = "Generative AI",
        ["ai/ml"]                      = "AI / ML",
        ["ai & ml"]                    = "AI / ML",
      };

  private static IReadOnlyDictionary<string, string>? _synonymMap;

  /// <summary>
  /// Call once per request with the loaded synonym map so DB-learned canonical forms
  /// take precedence over the hardcoded _canonicalNames fallback.
  /// </summary>
  public static void SetSynonymMap(IReadOnlyDictionary<string, string>? map) =>
      _synonymMap = map;

  private static string CanonicalizeToken(string raw)
  {
    // Strip leading/trailing punctuation artefacts: "CloudWatch)" → "CloudWatch"
    var cleaned = raw.Trim(' ', '\t', '(', ')', '[', ']', '"', '\'', ',', '.', ';', ':');
    // DB-learned synonym map takes precedence; _canonicalNames is the curated fallback
    if (_synonymMap is not null && _synonymMap.TryGetValue(cleaned, out var dbCanonical))
      return dbCanonical;
    if (_canonicalNames.TryGetValue(cleaned, out var canonical))
      return canonical;
    return cleaned;
  }

  private static bool IsLikelySkillToken(string skill)
  {
    if (string.IsNullOrWhiteSpace(skill)) return false;
    if (!char.IsLetter(skill[0])) return false;           // must start with a letter
    if (skill.EndsWith('.')) return false;                 // sentence fragment
    if (skill.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 5) return false; // too long
    // Single-word tokens > 22 chars are almost certainly concatenated phrases, not tech names
    if (!skill.Contains(' ') && skill.Length > 22) return false;
    var lower = skill.ToLowerInvariant();
    if (_softWords.Any(w => lower.Contains(w))) return false;
    return true;
  }

  /// <summary>
  /// Normalizes the SKILLS section. If aiCategories is provided (skill → category string),
  /// those AI-verified categories take precedence over the local keyword guesser.
  /// </summary>
  public static string Normalize(
      string resumeText,
      IReadOnlyDictionary<string, string>? aiCategories = null)
  {
    if (string.IsNullOrWhiteSpace(resumeText)) return resumeText;

    var lines  = resumeText.Split('\n').ToList();
    var (sStart, sEnd) = FindSkillsSection(lines);
    if (sStart < 0) return resumeText;

    // ── Step 1: collect all groups and their skills ────────────────────
    // groupLines[i] = (lineIndex, groupNameLower, originalLabel, List<string> skills)
    var groupLines = new List<(int LineIdx, string LabelLow, string Label, List<string> Skills)>();

    for (int i = sStart + 1; i < Math.Min(sEnd, lines.Count); i++)
    {
      var stripped = lines[i].TrimStart(' ', '\t', '•', '-', '*', '\r');
      var colonIdx = stripped.IndexOf(':');
      if (colonIdx <= 0) continue;

      var label     = stripped[..colonIdx].Trim();
      var skillsPart = stripped[(colonIdx + 1)..].Trim();
      if (string.IsNullOrWhiteSpace(skillsPart)) continue;

      var skills = skillsPart
          .Split(',')
          .Select(s => CanonicalizeToken(s.Trim()))
          .Where(s => IsLikelySkillToken(s) && !_genericTerms.Contains(s))
          .Distinct(StringComparer.OrdinalIgnoreCase)
          .ToList();

      if (skills.Count > 0)
        groupLines.Add((i, label.ToLowerInvariant(), label, skills));
    }

    if (groupLines.Count == 0) return resumeText;

    // ── Step 2: build merged group map (canonical lower-label → skills) ─
    // Move misplaced skills to their correct canonical group
    var merged = new Dictionary<string, (string DisplayLabel, List<string> Skills)>(StringComparer.OrdinalIgnoreCase);

    foreach (var (_, labelLow, label, skills) in groupLines)
    {
      _groupAccepts.TryGetValue(labelLow, out var accepts);

      // Ensure this group exists in merged
      if (!merged.ContainsKey(labelLow))
        merged[labelLow] = (label, []);

      foreach (var skill in skills)
      {
        // AI-verified category takes precedence; fall back to local keyword guesser
        var category = (aiCategories is not null &&
                        aiCategories.TryGetValue(skill, out var aiCat) &&
                        !string.IsNullOrWhiteSpace(aiCat))
            ? aiCat
            : SkillCategoryGuesser.GuessName(skill);

        // SoftSkill → always drop from Skills section
        if (category == "SoftSkill") continue;

        // "Other" in a known canonical group → stay where it is
        // "Other" in a non-canonical group → redirect to Tools (catch-all)
        if (category == "Other")
        {
          if (accepts is not null)
          {
            merged[labelLow].Skills.Add(skill);
          }
          else
          {
            // Non-canonical group — move unclassified skills to Tools
            const string toolsKey = "tools";
            if (!merged.ContainsKey(toolsKey))
              merged[toolsKey] = ("Tools", []);
            if (!merged[toolsKey].Skills.Contains(skill, StringComparer.OrdinalIgnoreCase))
              merged[toolsKey].Skills.Add(skill);
          }
          continue;
        }

        // Skill is acceptable in current group → keep it
        if (accepts is not null && accepts.Contains(category))
        {
          merged[labelLow].Skills.Add(skill);
          continue;
        }

        // Skill belongs elsewhere
        _categoryToGroup.TryGetValue(category, out var targetGroup);
        if (targetGroup is null ||
            targetGroup.Equals(label, StringComparison.OrdinalIgnoreCase))
        {
          // No canonical target or already in the right named group → keep
          merged[labelLow].Skills.Add(skill);
          continue;
        }

        // Move to target group
        var targetKey = targetGroup.ToLowerInvariant();
        if (!merged.TryGetValue(targetKey, out var tg))
        {
          merged[targetKey] = (targetGroup, []);
          tg = merged[targetKey];
        }
        if (!tg.Skills.Contains(skill, StringComparer.OrdinalIgnoreCase))
          tg.Skills.Add(skill);
      }
    }

    // ── Step 3: sort groups in canonical order ─────────────────────────
    // Only emit groups that have a known canonical position — non-canonical
    // groups from the original resume (Frontend, Observability & Debugging, etc.)
    // are suppressed; their skills were already redistributed above.
    var ordered = merged
        .Where(kv => kv.Value.Skills.Count > 0 && _groupOrder.ContainsKey(kv.Key))
        .OrderBy(kv => _groupOrder[kv.Key])
        .ToList();

    // ── Step 4: rebuild the SKILLS section lines ───────────────────────
    // Remove ALL non-blank content lines in the section (group lines, bullet artefacts,
    // standalone skill names, sentences — everything except blank spacing lines).
    // Only the section heading and blank separator lines are preserved.
    // The ordered groups are then re-inserted cleanly.
    var linesToRemove = new List<int>();
    for (int i = sStart + 1; i < Math.Min(sEnd, lines.Count); i++)
    {
      if (!string.IsNullOrWhiteSpace(lines[i]))
        linesToRemove.Add(i);
    }

    // Remove in reverse order so indices stay valid
    foreach (var idx in linesToRemove.AsEnumerable().Reverse())
      lines.RemoveAt(idx);

    // Recalculate sStart after removals (heading line index may have shifted — it didn't, removals were after it)
    // Insert new group lines after the heading
    int insertAt = sStart + 1;
    // Skip any blank lines immediately after heading
    while (insertAt < lines.Count &&
           string.IsNullOrWhiteSpace(lines[insertAt]))
      insertAt++;

    foreach (var kv in ordered)
    {
      var groupLine = $"{kv.Value.DisplayLabel}: {string.Join(", ", kv.Value.Skills)}";
      lines.Insert(insertAt, groupLine);
      insertAt++;
    }

    return string.Join('\n', lines);
  }

  // Known non-skills section headings — used to detect the end of the SKILLS section
  // even when the AI returns Title Case instead of ALL-CAPS headings.
  private static readonly HashSet<string> _nextSectionNames =
      new(StringComparer.OrdinalIgnoreCase)
      {
        "experience", "work experience", "professional experience", "employment history",
        "career history", "work history",
        "education", "education background", "educational qualification",
        "certifications", "certification", "achievements", "awards",
        "projects", "personal projects", "side projects",
        "summary", "professional summary", "objective", "profile",
        "declaration", "hobbies", "interests", "volunteer", "publications", "references",
      };

  // ── Helper: find SKILLS section ──────────────────────────────────────

  private static (int Start, int End) FindSkillsSection(List<string> lines)
  {
    int start = -1;
    for (int i = 0; i < lines.Count; i++)
    {
      var raw = lines[i].Trim();
      var t   = raw.ToUpperInvariant();
      if (start < 0 &&
          (t is "SKILLS" or "TECHNICAL SKILLS" || t.StartsWith("SKILLS ") || t.StartsWith("SKILL ")))
      {
        start = i;
        continue;
      }

      if (start >= 0 && i > start + 1)
      {
        // ALL-CAPS heading: use raw (original case) to avoid false positives like "SAML 2.0"
        // Require only letters and spaces so tech terms (HTML5, CI/CD, OAuth 2.0) don't match
        if (raw.Length > 0 && raw == t && raw.All(c => char.IsLetter(c) || c == ' ') && raw.Length <= 40)
          return (start, i);

        // Title Case / mixed — accept if it's a known non-skills section name
        var core = raw.TrimEnd(':');
        if (_nextSectionNames.Contains(core))
          return (start, i);
      }
    }
    return start >= 0 ? (start, lines.Count) : (-1, -1);
  }
}
