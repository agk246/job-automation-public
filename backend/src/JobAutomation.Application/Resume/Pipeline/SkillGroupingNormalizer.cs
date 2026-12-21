using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Normalises skill strings to a canonical form and groups them into
/// the five standard resume categories used by the prompt builder.
///
/// Two responsibilities:
///   1. Canonical form   — "c#" → "C#", "asp.net core" → "ASP.NET Core"
///   2. Category grouping — assigns each skill to the highest-confidence group
///
/// Used by ResumeFormatter and the AI prompt builder to produce a clean,
/// non-redundant SKILLS section.
/// </summary>
public static class SkillGroupingNormalizer
{
  // ── Canonical name map (lower → display) ─────────────────────────────
  private static readonly Dictionary<string, string> CanonicalNames =
    new(StringComparer.OrdinalIgnoreCase)
    {
      ["c#"]              = "C#",      ["csharp"]          = "C#",
      [".net"]            = ".NET",    ["dotnet"]          = ".NET",
      ["asp.net"]         = "ASP.NET Core", ["asp.net core"] = "ASP.NET Core",
      ["js"]              = "JavaScript", ["javascript"]   = "JavaScript",
      ["ts"]              = "TypeScript", ["typescript"]   = "TypeScript",
      ["nodejs"]          = "Node.js", ["node.js"]         = "Node.js",
      ["reactjs"]         = "React",   ["react.js"]        = "React",
      ["angularjs"]       = "Angular", ["angular.js"]      = "Angular",
      ["vuejs"]           = "Vue",     ["vue.js"]          = "Vue",
      ["pg"]              = "PostgreSQL", ["postgres"]     = "PostgreSQL",
      ["mssql"]           = "SQL Server", ["ms sql"]       = "SQL Server",
      ["t-sql"]           = "T-SQL",   ["tsql"]            = "T-SQL",
      ["k8s"]             = "Kubernetes", ["kube"]         = "Kubernetes",
      ["ci/cd"]           = "CI/CD",   ["cicd"]            = "CI/CD",
      ["aws"]             = "AWS",     ["azure"]           = "Azure",
      ["gcp"]             = "GCP",     ["firebase"]        = "Firebase",
      ["ef core"]         = "EF Core", ["entity framework"] = "EF Core",
      ["ef"]              = "EF Core",
      ["powerbi"]         = "Power BI", ["power bi"]       = "Power BI",
      ["msexcel"]         = "Excel",   ["ms excel"]        = "Excel",
      ["pl/sql"]          = "PL/SQL",  ["plsql"]           = "PL/SQL",
      ["ml"]              = "Machine Learning",
      ["ai"]              = "AI / ML",
      ["llm"]             = "LLM",
      ["github actions"]  = "GitHub Actions",
      ["gh actions"]      = "GitHub Actions",
      ["rabbitmq"]        = "RabbitMQ",
      ["kafka"]           = "Apache Kafka",
      ["kafka streams"]   = "Kafka Streams",
      ["kafka connect"]   = "Kafka Connect",
      ["kafka acls"]      = "Kafka ACLs",
      ["apache flink"]    = "Apache Flink",
      ["apache nifi"]     = "Apache NiFi",
      ["apache airflow"]  = "Apache Airflow",
      ["apache spark"]    = "Apache Spark",
      ["apache iceberg"]  = "Apache Iceberg",
      ["service bus"]     = "Azure Service Bus",
      // Security & Identity
      ["okta"]            = "Okta",
      ["azure ad"]        = "Azure AD",
      ["entra"]           = "Entra",
      ["oauth2"]          = "OAuth 2.0",
      ["oauth 2.0"]       = "OAuth 2.0",
      ["oidc"]            = "OIDC",
      ["openid connect"]  = "OpenID Connect",
      ["saml 2.0"]        = "SAML 2.0",
      ["jwt"]             = "JWT",
      ["sso"]             = "SSO",
      // Frontend
      ["html"]            = "HTML",
      ["css"]             = "CSS",
      ["sass"]            = "SASS",
      ["less"]            = "LESS",
      ["webpack"]         = "Webpack",
      ["babel"]           = "Babel",
      ["material-ui"]     = "Material-UI",
      ["mui"]             = "Material-UI"
    };

  // ── Skill category enum with Frontend ───────────────────────────────
  public enum SkillCategory
  {
    Frontend,
    Backend,
    DevOps,
    Data,
    Cloud,
    Mobile,
    Other
  }

  // ── Frontend skill detection set ────────────────────────────────────
  private static readonly HashSet<string> FrontendSkills = new()
  {
    "react", "angular", "vue", "javascript", "typescript", "html", "css", "sass", "less", "webpack", "babel", "material-ui", "mui"
  };

  public static bool IsFrontendSkill(string skill) =>
    FrontendSkills.Contains(skill.ToLowerInvariant());

  // ── Heatmap logic for frontend strength ─────────────────────────────
  public static int FrontendStrengthScore(IEnumerable<string> skills)
  {
    return skills.Count(s => IsFrontendSkill(s));
  }

  // ── Category assignment (ordered: first match wins) ───────────────────
  private static readonly (string[] Keywords, SkillGroup Group)[] CategoryRules =
  [
    // Add a Frontend category for grouping
    (new[] { "react", "angular", "vue", "javascript", "typescript", "html", "css", "sass", "less", "webpack", "babel", "material-ui", "mui" }, SkillGroup.Frontend),
    (new[] { "c#","java","python","go","kotlin","scala","rust","php","ruby","swift","r language","r","yaml","sql","typescript","javascript" }, SkillGroup.Languages),

    (
    [
    "asp.net",".net","ef core","entity framework",

    // Java ecosystem
    "spring","spring boot","spring mvc","spring webflux",
    "spring security","spring data jpa","spring cloud",
    "spring batch","spring integration","spring gateway",

    "hibernate","jpa","jakarta ee","java ee",

    "struts","play framework","dropwizard",
    "micronaut","quarkus","vert.x","helidon","netty",

    "jax-rs","jersey","resteasy",

    "mybatis","ibatis","eclipselink","openjpa",

    // architecture signals
    "microservices",
    "rest api","restful api",
    "distributed system",
    "client server",
    "multithreading",
    "oop",
    "object oriented",

    // Node / backend
    "node.js","node js","nodejs","express","nestjs",

    // Python backend
    "django","flask","fastapi",

    // Frontend frameworks
    "react","angular","vue","next.js","next js","nuxt","svelte",

    // styling frameworks
    "tailwind",

    // Data / streaming frameworks
    "apache spark","spark",
    "apache flink","flink",
    "kafka streams",
    "kafka connect",
    "apache airflow","airflow",
    "apache nifi","nifi",
    "prefect"
    ],
    SkillGroup.Frameworks
    ),

    (
    [
    "sql","mysql","postgresql","oracle","sql server",

    "relational database",
    "database design",
    "relational database design",
    "schema design",
    "data modeling",

    "query optimization",
    "query tuning",
    "performance tuning",
    "indexing",
    "normalization",

    "stored procedures",
    "pl/sql",
    "t-sql",

    "joins",
    "transactions",
    "acid",

    "etl",
    "data pipeline",

    "mongodb",
    "redis",
    "cassandra",
    "dynamodb",
    "cosmosdb",
    "sqlite",
    "mariadb",

    "snowflake",
    "bigquery",
    "redshift",
    "jsonb",
    "json",
    "delta lake",
    "apache iceberg","iceberg",
    "apache hudi","hudi",
    "data lakehouse"
    ],
    SkillGroup.Databases
    ),

    (
    [
    "aws","azure","gcp",
    "firebase",
    "cloudflare",
    "vercel",
    "netlify",

    "docker",
    "kubernetes",
    "terraform",
    "helm",
    "ansible",
    "argocd",

    "jenkins",
    "github actions",
    "azure devops",
    "ci/cd",

    "prometheus",
    "grafana",
    "datadog",
    "cloudwatch",
    "kibana",
    "opensearch",

    "logging",
    "monitoring",

    "load balancing",
    "nginx",
    "apache",

    // AWS services
    "api gateway","apigateway",
    "eventbridge",
    "iam",
    "quicksight",
    "sqs","sns","ses",
    "route 53","route53",
    "cloudfront",
    "elastic beanstalk",
    "step functions",
    "cognito",
    "secrets manager",
    "systems manager",
    "waf",

    // Azure services
    "azure app service",
    "azure functions",
    "azure service bus",
    "azure blob",
    "azure sql",
    "azure monitor",
    "azure pipelines",
    "azure event hubs","event hubs",
    "azure aks","aks",
    "azure data lake gen2","adls gen2",
    "data lake gen2",

    // AWS streaming
    "aws msk","msk",
    "amazon msk",

    // Observability
    "opentelemetry",
    "dag-level sla","dag level sla",

    // Remote access / infrastructure
    "rdp",
    "terminal services"
    ],
    SkillGroup.CloudDevOps
    ),

    (
    [
    "oauth", "oauth 2.0",
    "jwt",
    "openid", "oidc",
    "saml", "saml 2.0",
    "sso",
    "ldap",
    "keycloak",
    "auth0",
    "okta",
    "azure ad",
    "entra",
    "identity server",
    "owasp",
    "ssl", "tls",
    "devsecops",
    "penetration",
    "vault",
    "snyk",
    "appsec",
    "mfa",
    "2fa",
    "rbac",
    "zero trust",
    "kafka acls","kafka acl",
    "mtls","mutual tls"
    ],
    SkillGroup.Security
    ),

    (
    [
    "git",
    "jira",
    "postman",
    "swagger",
    "figma",
    "confluence",
    "notion",
    "trello",

    "vs code",
    "vscode",
    "intellij",
    "visual studio",

    "xunit",
    "nunit",
    "pytest",
    "jest",
    "playwright",
    "selenium",
    "cypress",
    "junit",
    "mockito",

    "kafka",
    "rabbitmq",
    "service bus",

    "openai",
    "langchain",
    "semantic kernel",
    "machine learning",
    "llm",

    "pandas",
    "numpy",
    "scikit",

    // BI / analytics
    "power bi",
    "tableau",
    "looker",
    "excel",
    "power query",
    "dax",
    "ssrs",
    "ssis",

    // process signals
    "agile",
    "scrum",
    "sprint planning",
    "code review",
    "production support"
    ],
    SkillGroup.Tools
    ),

    (
    [
    // Communication & interpersonal
    "communication",
    "written communication",
    "verbal communication",
    "presentation",
    "interpersonal",

    // Leadership & management
    "manage engineer",
    "lead project",
    "project delivery",
    "lead deliver",
    "mentorship",
    "mentoring",
    "coaching",
    "autonomy",
    "operate autonomous",
    "team lead",
    "people management",

    // Personal strengths
    "problem-solving",
    "problem solving",
    "analytical",
    "critical thinking",
    "adaptability",
    "time management",
    "organisational",
    "organizational",
    "attention to detail",
    "self-motivated",
    "proactive",
    "fast learner",
    "multitask",
    "collaboration",
    "teamwork",
    "stakeholder",
    "negotiation",
    "conflict resolution",
    "emotional intelligence",
    "work ethic"
    ],
    SkillGroup.SoftSkill
    ),

    (
    [
    // .NET / Microsoft build
    "msbuild",
    "dotnet cli",
    ".net cli",

    // JavaScript / Node package managers & bundlers
    "npm",
    "yarn",
    "pnpm",
    "webpack",
    "vite",
    "rollup",
    "parcel",
    "esbuild",
    "babel",
    "turbo","turborepo",

    // JVM build tools
    "maven",
    "gradle",
    "ant",

    // Other build / package managers
    "make",
    "cmake",
    "cargo",
    "pip",
    "poetry",
    "pipenv",
    "nuget",
    "composer"
    ],
    SkillGroup.BuildTool
    )
  ];

  // ── Public API ────────────────────────────────────────────────────────

  /// <summary>Converts a raw skill string to its canonical display name.</summary>
  public static string Canonicalize(string skill)
  {
    var trimmed = skill.Trim();
    return CanonicalNames.TryGetValue(trimmed, out var canonical) ? canonical : trimmed;
  }

  /// <summary>
  /// Groups and deduplicates a flat skill list into the five resume categories.
  /// Returns categories in display order, each with a deduplicated skill list.
  /// </summary>
  public static SkillGroupResult Group(IEnumerable<string> skills)
  {
    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    var buckets = new Dictionary<SkillGroup, List<string>>
    {
      [SkillGroup.Frontend]   = [],
      [SkillGroup.Languages]   = [],
      [SkillGroup.Frameworks]  = [],
      [SkillGroup.Databases]   = [],
      [SkillGroup.CloudDevOps] = [],
      [SkillGroup.Security]    = [],
      [SkillGroup.SoftSkill]   = [],
      [SkillGroup.BuildTool]   = [],
      [SkillGroup.Tools]       = [],
    };

    foreach (var raw in skills)
    {
      if (string.IsNullOrWhiteSpace(raw)) continue;

      var canonical = Canonicalize(raw);
      if (!seen.Add(canonical)) continue;   // deduplicate

      var group = AssignGroup(canonical);
      buckets[group].Add(canonical);
    }

    return new SkillGroupResult(
        buckets[SkillGroup.Frontend],
        buckets[SkillGroup.Languages],
        buckets[SkillGroup.Frameworks],
        buckets[SkillGroup.Databases],
        buckets[SkillGroup.CloudDevOps],
        buckets[SkillGroup.Security],
        buckets[SkillGroup.SoftSkill],
        buckets[SkillGroup.BuildTool],
        buckets[SkillGroup.Tools]);
  }

  /// <summary>
  /// Formats grouped skills into the standard resume SKILLS block text.
  /// </summary>
  public static string FormatSkillsSection(SkillGroupResult grouped)
  {
    var lines = new List<string> { "SKILLS" };

    void AddLine(string label, List<string> items)
    {
      if (items.Count > 0)
        lines.Add($"{label}: {string.Join(", ", items)}");
    }

    AddLine("Frontend",      grouped.Frontend);
    AddLine("Languages",      grouped.Languages);
    AddLine("Frameworks",     grouped.Frameworks);
    AddLine("Databases",      grouped.Databases);
    AddLine("Cloud & DevOps", grouped.CloudDevOps);
    AddLine("Security",       grouped.Security);
    AddLine("Build Tools",    grouped.BuildTool);
    AddLine("Soft Skills",    grouped.SoftSkill);
    AddLine("Tools",          grouped.Tools);

    return string.Join("\n", lines);
  }

  // ── Private ───────────────────────────────────────────────────────────

  internal static SkillGroup AssignGroup(string skill)
  {
    var lower = skill.ToLowerInvariant();
    foreach (var (keywords, group) in CategoryRules)
    {
      if (keywords.Any(k => lower.Contains(k)))
        return group;
    }
    return SkillGroup.Tools; // default bucket
  }
}

public enum SkillGroup { Frontend, Languages, Frameworks, Databases, CloudDevOps, Security, SoftSkill, BuildTool, Tools }

public record SkillGroupResult(
    List<string> Frontend,
    List<string> Languages,
    List<string> Frameworks,
    List<string> Databases,
    List<string> CloudDevOps,
    List<string> Security,
    List<string> SoftSkill,
    List<string> BuildTool,
    List<string> Tools)
{
  public List<string> All =>
    [..Frontend, ..Languages, ..Frameworks, ..Databases, ..CloudDevOps, ..Security, ..SoftSkill, ..BuildTool, ..Tools];
}
