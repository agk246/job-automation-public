namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Scans a master resume and scores how well it fits each ResumeRole.
///
/// Scoring uses signal presence:
///   confidence = (matched signals / total signals for role) × 100
///
/// FullStack requires strong signals in BOTH backend AND frontend buckets.
/// </summary>
public static class RoleAnalyzer
{
  // ── Signal sets ────────────────────────────────────────────────────────

  private static readonly string[] BackendSignals =
  [
    "c#", ".net", "asp.net", "java", "spring", "kotlin", "scala", "rest api",
    "microservices", "ef core", "entity framework", "rabbitmq", "kafka",
    "redis", "api gateway", "grpc", "signalr", "web api", "minimal api",
    "cqrs", "mediator", "event driven", "dapper", "linq",
  ];

  private static readonly string[] FrontendSignals =
  [
    "react", "angular", "vue", "svelte", "javascript", "typescript",
    "html", "css", "scss", "sass", "tailwind", "bootstrap", "material ui",
    "redux", "ngrx", "rxjs", "next.js", "nuxt", "webpack", "vite", "figma",
    "responsive design", "accessibility", "wcag",
  ];

  private static readonly string[] CloudSignals =
  [
    "aws", "azure", "gcp", "google cloud", "docker", "kubernetes", "k8s",
    "terraform", "ansible", "helm", "argocd", "jenkins", "github actions",
    "ci/cd", "gitlab ci", "prometheus", "grafana", "datadog", "cloudwatch",
    "infrastructure as code", "iac", "service mesh", "istio", "linux",
    "bash", "shell script", "powershell",
  ];

  private static readonly string[] DataSignals =
  [
    "power bi", "tableau", "sql", "excel", "pandas", "numpy", "data analysis",
    "data analytics", "reporting", "etl", "dax", "looker", "ssis", "ssrs",
    "pivot table", "vlookup", "r language", "data warehouse", "snowflake",
    "bigquery", "redshift", "data cleaning", "data visuali",
  ];

  // ── Synthetic job descriptions (used when no job context is provided) ──

  public static readonly Dictionary<ResumeRole, string> SyntheticJobDescriptions = new()
  {
    [ResumeRole.Backend] =
      "We are looking for a Backend Software Engineer with expertise in building scalable " +
      "microservices, RESTful APIs, and cloud-native applications. " +
      "Required: ASP.NET Core or Java/Spring Boot, SQL databases, Docker, CI/CD, Redis, " +
      "event-driven architecture (Kafka/RabbitMQ), and strong systems design skills.",

    [ResumeRole.FullStack] =
      "We are looking for a Full Stack Developer experienced in both frontend and backend. " +
      "Required: React or Angular (frontend), .NET Core or Node.js (backend), " +
      "REST APIs, SQL/NoSQL databases, Docker, TypeScript, CI/CD, and responsive design.",

    [ResumeRole.Frontend] =
      "We are looking for a Frontend Developer with expertise in modern JavaScript frameworks. " +
      "Required: React or Angular, TypeScript, HTML/CSS, state management (Redux/NgRx), " +
      "responsive design, performance optimization, accessibility (WCAG), and unit testing.",

    [ResumeRole.CloudDevOps] =
      "We are looking for a Cloud/DevOps Engineer with expertise in cloud infrastructure " +
      "and automation. Required: AWS/Azure/GCP, Kubernetes, Docker, Terraform, CI/CD, " +
      "Infrastructure as Code, monitoring (Prometheus/Grafana), scripting, and GitOps.",

    [ResumeRole.DataAnalyst] =
      "We are looking for a Data Analyst with expertise in SQL, reporting, and visualization. " +
      "Required: SQL, Power BI or Tableau, Excel, Python (pandas), data cleaning, " +
      "ETL pipelines, dashboard creation, DAX, and stakeholder reporting.",
  };

  // ── Display metadata ───────────────────────────────────────────────────

  public static readonly Dictionary<ResumeRole, (string Display, string Tag)> RoleMetadata = new()
  {
    [ResumeRole.Backend]     = ("Backend Engineer",        "Backend"),
    [ResumeRole.FullStack]   = ("Full Stack Developer",    "FullStack"),
    [ResumeRole.Frontend]    = ("Frontend Developer",      "Frontend"),
    [ResumeRole.CloudDevOps] = ("Cloud / DevOps Engineer", "CloudDevOps"),
    [ResumeRole.DataAnalyst] = ("Data Analyst",            "DataAnalyst"),
  };

  // ── Public API ─────────────────────────────────────────────────────────

  /// <summary>
  /// Returns all roles scored against the resume, ordered by confidence descending.
  /// </summary>
  public static IReadOnlyList<RoleRecommendation> Analyze(string resumeText)
  {
    var lower = resumeText.ToLowerInvariant();

    var backendMatches  = MatchSignals(lower, BackendSignals);
    var frontendMatches = MatchSignals(lower, FrontendSignals);
    var cloudMatches    = MatchSignals(lower, CloudSignals);
    var dataMatches     = MatchSignals(lower, DataSignals);

    var backendConf  = Score(backendMatches.Count, BackendSignals.Length);
    var frontendConf = Score(frontendMatches.Count, FrontendSignals.Length);

    // FullStack requires both backend AND frontend presence
    var fullStackConf = backendConf >= 20 && frontendConf >= 20
        ? Math.Min(backendConf, frontendConf) + Math.Abs(backendConf - frontendConf) / 4
        : 0;
    fullStackConf = Math.Min(fullStackConf, 100);

    List<RoleRecommendation> all =
    [
      Build(ResumeRole.Backend,     backendConf,    backendMatches),
      Build(ResumeRole.FullStack,   fullStackConf,  [..backendMatches.Take(3), ..frontendMatches.Take(3)]),
      Build(ResumeRole.Frontend,    frontendConf,   frontendMatches),
      Build(ResumeRole.CloudDevOps, Score(cloudMatches.Count, CloudSignals.Length), cloudMatches),
      Build(ResumeRole.DataAnalyst, Score(dataMatches.Count, DataSignals.Length),   dataMatches),
    ];

    return [..all.OrderByDescending(r => r.Confidence)];
  }

  /// <summary>Returns the top N recommended roles, always at least 1.</summary>
  public static IReadOnlyList<RoleRecommendation> TopRoles(string resumeText, int take = 3)
  {
    var all = Analyze(resumeText);
    return [..all.Take(Math.Max(1, take))];
  }

  // ── Helpers ───────────────────────────────────────────────────────────

  private static List<string> MatchSignals(string lower, string[] signals)
    => signals.Where(s => lower.Contains(s, StringComparison.Ordinal)).ToList();

  private static int Score(int matched, int total)
    => total == 0 ? 0 : (int)Math.Round((double)matched / total * 100);

  private static RoleRecommendation Build(
      ResumeRole role, int confidence, List<string> signals)
  {
    var (display, tag) = RoleMetadata[role];
    return new RoleRecommendation(role, display, tag, confidence, [..signals.Take(6)]);
  }
}
