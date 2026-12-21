using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Step 2b — For each required job skill, determine how it is covered in the resume:
///   Direct  — verbatim phrase found (or known alias)
///   Partial — transferable equivalent found, or significant word overlap
///   Gap     — no trace at all
///
/// Waterfall (matches ResumeSkillMapper priority order):
///   1. Verbatim phrase
///   2. Known alias dictionary (bidirectional)
///   3. TransferabilityMap.IsTransferable
///   4. Significant-word overlap (≥1 word with ≥4 chars)
///   5. GAP
/// </summary>
public static class ResumeSkillCoverageMapper
{
  // ── Same alias dictionary as ResumeSkillMapper (kept in sync) ─────────
  private static readonly Dictionary<string, string[]> _aliases =
    new(StringComparer.OrdinalIgnoreCase)
    {
      // .NET / Java
      ["ef core"]          = ["entity framework", "entityframework", "efcore"],
      ["entity framework"] = ["ef core", "efcore", "entityframeworkcore"],
      [".net core"]        = [".net", "dotnet core", "dotnet", "asp.net core", "aspnet"],
      ["asp.net core"]     = [".net core", ".net", "aspnet", "aspnetcore"],
      ["web api"]          = ["webapi", "rest api", "restful api", "http api"],
      ["spring boot"]      = ["spring", "springframework", "spring framework"],
      ["hibernate"]        = ["jpa", "java persistence", "orm"],
      ["j2ee"]             = ["java ee", "jakarta ee", "java enterprise edition", "j2 ee"],
      ["java ee"]          = ["j2ee", "jakarta ee", "java enterprise"],
      ["jakarta ee"]       = ["j2ee", "java ee"],
      ["ibm mq"]           = ["jms", "mq", "message queue", "activemq", "rabbitmq"],
      ["jms"]              = ["ibm mq", "activemq", "rabbitmq", "kafka", "messaging"],
      ["maven"]            = ["mvn"],
      ["gradle"]           = ["gradle build"],
      // Databases
      ["sql server"]       = ["mssql", "t-sql", "tsql", "ms sql", "sqlserver"],
      ["postgresql"]       = ["postgres", "pg"],
      ["mongodb"]          = ["mongo", "mongo db"],
      ["elasticsearch"]    = ["elastic search", "opensearch", "elk"],
      ["redis"]            = ["redis cache", "elasticache"],
      // Cloud / DevOps
      ["azure devops"]     = ["ado", "tfs", "team foundation"],
      ["kubernetes"]       = ["k8s", "container orchestration"],
      ["docker"]           = ["containerisation", "containerization"],
      ["terraform"]        = ["iac", "infrastructure as code"],
      ["ci/cd"]            = ["continuous integration", "continuous delivery", "continuous deployment"],
      ["github actions"]   = ["gh actions", "gha"],
      ["aws"]              = ["amazon web services", "amazon aws"],
      ["azure"]            = ["microsoft azure", "ms azure"],
      // Frontend
      ["javascript"]       = ["js", "ecmascript", "es6", "es2015"],
      ["typescript"]       = ["ts"],
      ["node.js"]          = ["nodejs", "node js"],
      ["react"]            = ["reactjs", "react.js"],
      ["angular"]          = ["angularjs", "angular js", "ng"],
      // Auth / Security
      ["oauth2"]           = ["oauth", "oauth 2.0", "openid connect", "oidc"],
      ["jwt"]              = ["json web token", "bearer token"],
      // Messaging
      ["apache kafka"]     = ["kafka", "event streaming"],
      ["rabbitmq"]         = ["message queue", "amqp"],
      // Testing
      ["unit testing"]     = ["xunit", "nunit", "junit", "mstest", "pytest", "jasmine"],
      ["playwright"]       = ["pw"],
      // Data
      ["power bi"]         = ["powerbi", "power-bi", "ms bi"],
      // Methodology
      ["agile"]            = ["scrum", "kanban", "sprint planning"],
      ["microservices"]    = ["microservice", "distributed architecture", "service-oriented"],
      ["rest api"]         = ["restful", "restful api", "http api", "web api"],
      ["graphql"]          = ["gql", "graph ql"],
      ["git"]              = ["github", "gitlab", "bitbucket", "version control"],
    };

  public static SkillCoverageResult Map(List<string> jobSkills, string resumeText)
  {
    var direct  = new List<string>();
    var partial = new List<string>();
    var gaps    = new List<string>();

    if (string.IsNullOrWhiteSpace(resumeText))
    {
      gaps.AddRange(jobSkills);
      return new SkillCoverageResult(direct, partial, gaps);
    }

    var resumeLower = resumeText.ToLowerInvariant();

    foreach (var skill in jobSkills)
    {
      if (string.IsNullOrWhiteSpace(skill)) continue;
      var skillLower = skill.ToLowerInvariant();

      // 1. Verbatim phrase match
      if (resumeLower.Contains(skillLower))
      {
        direct.Add(skill);
        continue;
      }

      // 2. Known alias match (forward)
      if (_aliases.TryGetValue(skill, out var aliases) &&
          aliases.Any(a => resumeLower.Contains(a.ToLowerInvariant())))
      {
        direct.Add(skill);
        continue;
      }

      // 3. Reverse alias — job uses an alias of something in the resume
      var reverseHit = false;
      foreach (var (canonical, aliasList) in _aliases)
      {
        if (aliasList.Any(a => a.Equals(skillLower, StringComparison.OrdinalIgnoreCase))
            && resumeLower.Contains(canonical.ToLowerInvariant()))
        {
          direct.Add(skill);
          reverseHit = true;
          break;
        }
      }
      if (reverseHit) continue;

      // 4. TransferabilityMap — known equivalent in resume
      if (TransferabilityMap.IsTransferable(skill, resumeLower, out _))
      {
        partial.Add(skill);
        continue;
      }

      // 5. Significant-word overlap (≥1 word, ≥4 chars found in resume)
      var words = Regex.Split(skillLower, @"[\s\-/\.]+")
                       .Where(w => w.Length >= 4)
                       .ToList();

      if (words.Count > 0 && words.Any(w => resumeLower.Contains(w)))
      {
        partial.Add(skill);
        continue;
      }

      // 6. GAP — skip unrealistically long phrases
      if (skill.Length <= 40)
        gaps.Add(skill);
    }

    return new SkillCoverageResult(direct, partial, gaps);
  }
}

public record SkillCoverageResult(
  List<string> Direct,   // already in resume — highlight prominently
  List<string> Partial,  // related/equivalent experience — reframe to match
  List<string> Gaps      // missing entirely — weave into bullets naturally
);
