using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Normalises extracted skill names against a synonym map.
///
/// Two operating modes:
///   Static  — Normalize(skills)           uses the built-in seed map (fast, zero DB)
///   Dynamic — Normalize(skills, dbMap)    merges built-in seeds + live DB map
///
/// Auto-detection:
///   DetectNewVariants(skills, dbMap) returns (raw, canonical) pairs for skills
///   that are not yet in the DB map but can be resolved via version-stripping or
///   casing heuristics. The caller persists these via ISkillSynonymRepository.
/// </summary>
public static class SkillNormalizer
{
  // ── Built-in seed map (always available, no DB required) ─────────────
  // Keys are lowercase. These are also seeded into the DB on first migration.
  public static readonly Dictionary<string, string> SeedMap =
      new(StringComparer.OrdinalIgnoreCase)
      {
        // .NET
        [".net core"]            = ".NET",
        [".net 6"]               = ".NET",
        [".net 7"]               = ".NET",
        [".net 8"]               = ".NET",
        [".net 9"]               = ".NET",
        [".net 10"]              = ".NET",
        ["asp.net"]              = "ASP.NET Core",
        ["asp.net mvc"]          = "ASP.NET Core",
        ["dotnet"]               = ".NET",
        ["c# .net"]              = "C#",
        // JavaScript / TypeScript
        ["reactjs"]              = "React",
        ["react.js"]             = "React",
        ["vuejs"]                = "Vue.js",
        ["vue"]                  = "Vue.js",
        ["angularjs"]            = "Angular",
        ["nodejs"]               = "Node.js",
        ["node"]                 = "Node.js",
        ["nextjs"]               = "Next.js",
        ["nestjs"]               = "NestJS",
        ["express.js"]           = "Express",
        ["expressjs"]            = "Express",
        ["js"]                   = "JavaScript",
        ["ts"]                   = "TypeScript",
        // Java — including concatenated AI artefacts
        ["j2ee"]                 = "J2EE",
        ["java ee"]              = "J2EE",
        ["spring"]               = "Spring Boot",
        ["spring mvc"]           = "Spring Boot",
        ["spring framework"]     = "Spring Boot",
        ["springboot"]           = "Spring Boot",
        ["spring-boot"]          = "Spring Boot",
        ["hibernate"]            = "Hibernate",
        ["hibernateorm"]         = "Hibernate",
        ["hibernate orm"]        = "Hibernate",
        ["jpahibernate"]         = "Hibernate",
        ["jpa/hibernate"]        = "Hibernate",
        // Java version variants
        ["java8"]                = "Java",
        ["java 8"]               = "Java",
        ["java11"]               = "Java",
        ["java 11"]              = "Java",
        ["java17"]               = "Java",
        ["java 17"]              = "Java",
        ["java21"]               = "Java",
        ["java 21"]              = "Java",
        // Python
        ["py"]                   = "Python",
        ["fast api"]             = "FastAPI",
        // Databases
        ["mssql"]                = "SQL Server",
        ["ms sql"]               = "SQL Server",
        ["microsoft sql server"] = "SQL Server",
        ["postgres"]             = "PostgreSQL",
        ["mongo"]                = "MongoDB",
        ["elastic"]              = "Elasticsearch",
        ["dynamo"]               = "DynamoDB",
        ["dynamo db"]            = "DynamoDB",
        ["cosmos db"]            = "Cosmos DB",
        ["cosmos"]               = "Cosmos DB",
        ["big query"]            = "BigQuery",
        // Cloud
        ["amazon web services"]  = "AWS",
        ["microsoft azure"]      = "Azure",
        ["google cloud"]         = "GCP",
        ["google cloud platform"]= "GCP",
        // DevOps / infra
        ["k8s"]                  = "Kubernetes",
        ["kube"]                 = "Kubernetes",
        ["tf"]                   = "Terraform",
        ["github actions"]       = "GitHub Actions",
        ["azure devops"]         = "Azure DevOps",
        ["ado"]                  = "Azure DevOps",
        ["jenkins ci"]           = "Jenkins",
        // Messaging
        ["apache kafka"]         = "Kafka",
        ["rabbit mq"]            = "RabbitMQ",
        ["service bus"]          = "Azure Service Bus",
        ["aws sqs"]              = "SQS",
        // API / Architecture
        ["rest"]                 = "REST API",
        ["restful"]              = "REST API",
        ["restful api"]          = "REST API",
        ["grpc"]                 = "gRPC",
        ["ci/cd"]                = "CI/CD",
        ["ci cd"]                = "CI/CD",
        ["git hub"]              = "GitHub",
        ["nosql"]                = "NoSQL",
        // AI / ML
        ["open ai"]              = "OpenAI",
        ["lang chain"]           = "LangChain",
        ["semantic kernel"]      = "Semantic Kernel",
        ["hugging face"]         = "Hugging Face",
        // Data / BI — concatenated AI artefacts
        ["lookerstudio"]         = "Looker Studio",
        ["looker studio"]        = "Looker Studio",
        ["powerbi"]              = "Power BI",
        ["power-bi"]             = "Power BI",
        ["power bi desktop"]     = "Power BI",
        ["msbi"]                 = "Power BI",
        ["etltools"]             = "ETL",
        ["etl tools"]            = "ETL",
        ["etl/elt"]              = "ETL",
        ["datavisualizationtools"] = "Data Visualization",
        ["data visualization tools"] = "Data Visualization",
        ["datavisualization"]    = "Data Visualization",
        ["relationaldatabases"]  = "Relational Databases",
        ["relational database"]  = "Relational Databases",
        ["relationaldatabase"]   = "Relational Databases",
        // Other common concatenated forms
        ["aspnetcore"]           = "ASP.NET Core",
        ["asp-net-core"]         = "ASP.NET Core",
        ["entityframework"]      = "Entity Framework",
        ["entityframeworkcore"]  = "Entity Framework Core",
        ["githubactions"]        = "GitHub Actions",
        ["azuredevops"]          = "Azure DevOps",
        ["googlecloud"]          = "GCP",
        // .NET ecosystem short forms
        ["ef"]                   = "Entity Framework",
        ["ef core"]              = "Entity Framework Core",
        ["wpf"]                  = "WPF",
        ["wcf"]                  = "WCF",
        ["signalr"]              = "SignalR",
        ["blazor"]               = "Blazor",
        ["maui"]                 = ".NET MAUI",
        // Azure short forms
        ["adf"]                  = "Azure Data Factory",
        ["aks"]                  = "Azure Kubernetes Service",
        ["acr"]                  = "Azure Container Registry",
        ["apim"]                 = "Azure API Management",
        // AWS short forms
        ["sqs"]                  = "Amazon SQS",
        ["sns"]                  = "Amazon SNS",
        ["ec2"]                  = "Amazon EC2",
        ["s3"]                   = "Amazon S3",
        ["rds"]                  = "Amazon RDS",
        // Kubernetes / DevOps
        ["k3s"]                  = "Kubernetes",
        ["helm"]                 = "Helm",
        ["argocd"]               = "ArgoCD",
        ["otel"]                 = "OpenTelemetry",
        ["opentelemetry"]        = "OpenTelemetry",
        // Databases
        ["pgsql"]                = "PostgreSQL",
        ["postgre sql"]          = "PostgreSQL",
        ["mdb"]                  = "MongoDB",
        ["redshift"]             = "Amazon Redshift",
        // Messaging
        ["rmq"]                  = "RabbitMQ",
        // ML / AI
        ["sklearn"]              = "scikit-learn",
        ["sk-learn"]             = "scikit-learn",
        ["pytorch"]              = "PyTorch",
        ["tensorflow"]           = "TensorFlow",
        ["pyspark"]              = "PySpark",
        // Java
        ["jpa"]                  = "JPA / Hibernate",
        ["orm"]                  = "ORM",
      };

  // ── Version-strip pattern: "Spring Boot 3.2" → "Spring Boot" ─────────
  private static readonly Regex VersionSuffixRx =
      new(@"\s+v?\d+(\.\d+)*\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

  // ── Whitespace / dot normalization: "node js" → "nodejs", "node.js" → "nodejs"
  private static readonly Regex WhitespaceDotRx =
      new(@"[\s.\-]+", RegexOptions.Compiled);

  // ── Public API ─────────────────────────────────────────────────────────

  /// <summary>
  /// Normalise using built-in seed map only (no DB needed).
  /// Used in tests and fallback paths.
  /// </summary>
  public static List<string> Normalize(IEnumerable<string> skills)
      => Normalize(skills, null);

  /// <summary>
  /// Normalise using the merged map (DB map overrides/extends seeds).
  /// dbMap comes from ISkillSynonymRepository.GetMapAsync().
  /// </summary>
  public static List<string> Normalize(
      IEnumerable<string> skills,
      Dictionary<string, string>? dbMap)
  {
    var seen   = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var result = new List<string>();

    foreach (var raw in skills)
    {
      if (string.IsNullOrWhiteSpace(raw)) continue;
      var canonical = Canonicalize(raw.Trim(), dbMap);
      if (seen.Add(canonical))
        result.Add(canonical);
    }

    return result;
  }

  /// <summary>
  /// Detects skills that are new variants not yet in the DB map.
  /// Returns (rawForm, resolvedCanonical) pairs ready for ISkillSynonymRepository.RecordVariantAsync.
  ///
  /// Detection strategies (in order):
  ///   1. DB map already covers it → skip (already known)
  ///   2. Version suffix stripping: "Kafka 3.5" → "Kafka"
  ///   3. Known-prefix match: ".NET 11" starts with ".net" seed key
  ///   4. Common JS suffix removal: "TypeScriptJS" → "TypeScript"
  /// </summary>
  public static IEnumerable<(string Raw, string Canonical)> DetectNewVariants(
      IEnumerable<string> skills,
      Dictionary<string, string>? dbMap)
  {
    foreach (var raw in skills)
    {
      if (string.IsNullOrWhiteSpace(raw)) continue;
      var trimmed = raw.Trim();

      // Already in DB map — nothing new to record
      if (dbMap is not null && dbMap.ContainsKey(trimmed)) continue;
      // Already in seed map — seeded entry, skip
      if (SeedMap.ContainsKey(trimmed)) continue;

      // Try version stripping
      var stripped = VersionSuffixRx.Replace(trimmed, string.Empty).Trim();
      if (!stripped.Equals(trimmed, StringComparison.OrdinalIgnoreCase) && stripped.Length > 1)
      {
        // stripped is a shorter form — check if it's a known canonical
        var canonical = Canonicalize(stripped, dbMap);
        if (!canonical.Equals(stripped, StringComparison.OrdinalIgnoreCase) ||
            IsKnownCanonical(stripped, dbMap))
        {
          yield return (trimmed, canonical);
          continue;
        }
      }

      // Strategy 3 (short-form lookup) removed — entries now live in SeedMap

      // Strategy 4: whitespace/dot normalization — "node js" → "nodejs" → seed → "Node.js"
      var collapsed = WhitespaceDotRx.Replace(trimmed, "");
      if (!collapsed.Equals(trimmed, StringComparison.OrdinalIgnoreCase) && collapsed.Length > 1)
      {
        var canonical = Canonicalize(collapsed, dbMap);
        if (!canonical.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
        {
          yield return (trimmed, canonical);
          continue;
        }
      }

      // Strategy 5: JS-suffix removal — "TypeScriptJS" → "TypeScript"
      if (trimmed.EndsWith("js", StringComparison.OrdinalIgnoreCase) && trimmed.Length > 4)
      {
        var withoutJs = trimmed[..^2].TrimEnd('.');
        var canonical = Canonicalize(withoutJs, dbMap);
        if (!canonical.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
        {
          yield return (trimmed, canonical);
          continue;
        }
      }

      // Strategy 6: all-caps normalisation — "KUBERNETES" → "Kubernetes" via seed lookup
      if (trimmed == trimmed.ToUpperInvariant() && trimmed.Length > 2)
      {
        var titleCase = System.Globalization.CultureInfo.InvariantCulture
            .TextInfo.ToTitleCase(trimmed.ToLowerInvariant());
        var canonical = Canonicalize(titleCase, dbMap);
        if (!canonical.Equals(trimmed, StringComparison.OrdinalIgnoreCase) ||
            IsKnownCanonical(titleCase, dbMap))
        {
          yield return (trimmed, canonical.Equals(titleCase, StringComparison.OrdinalIgnoreCase)
              ? titleCase : canonical);
          continue;
        }
      }

      // Strategy 7: CamelCase split — "SpringBoot" → "Spring Boot", "HibernateORM" → "Hibernate ORM"
      // Only applies when the string contains no spaces and has an internal uppercase letter
      // (skips single-word proper names like "JavaScript" which are already in SeedMap).
      if (!trimmed.Contains(' ') && CamelCaseBoundaryRx.IsMatch(trimmed))
      {
        var spaced    = CamelCaseBoundaryRx.Replace(trimmed, "$1 $2").Trim();
        var canonical = Canonicalize(spaced, dbMap);
        // Record the variant if the split form resolves to something different
        if (!canonical.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
        {
          yield return (trimmed, canonical);
          continue;
        }
        // Even if unresolved, record spaced form as canonical so it is stored cleanly
        if (!spaced.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
          yield return (trimmed, spaced);
      }
    }
  }

  // Matches a lowercase→uppercase boundary inside a word (true CamelCase joint)
  private static readonly Regex CamelCaseBoundaryRx =
      new(@"([a-z])([A-Z])", RegexOptions.Compiled);

  // ── Internal helpers ──────────────────────────────────────────────────

  private static string Canonicalize(string skill, Dictionary<string, string>? dbMap)
  {
    // 1. DB map takes priority (admin/auto overrides seeds)
    if (dbMap is not null && dbMap.TryGetValue(skill, out var dbResult)) return dbResult;

    // 2. Exact seed match
    if (SeedMap.TryGetValue(skill, out var seedResult)) return seedResult;

    // 3. Prefix match — handles "Spring Boot 3", ".NET 11 Preview"
    foreach (var (key, value) in SeedMap)
    {
      if (skill.StartsWith(key, StringComparison.OrdinalIgnoreCase) &&
          (skill.Length == key.Length || !char.IsLetter(skill[key.Length])))
        return value;
    }

    // 4. DB prefix match
    if (dbMap is not null)
    {
      foreach (var (key, value) in dbMap)
      {
        if (skill.StartsWith(key, StringComparison.OrdinalIgnoreCase) &&
            (skill.Length == key.Length || !char.IsLetter(skill[key.Length])))
          return value;
      }
    }

    return skill;
  }

  private static bool IsKnownCanonical(string skill, Dictionary<string, string>? dbMap)
  {
    var lower = skill.ToLowerInvariant();
    if (SeedMap.Values.Any(v => v.Equals(skill, StringComparison.OrdinalIgnoreCase))) return true;
    if (dbMap is not null && dbMap.Values.Any(v => v.Equals(skill, StringComparison.OrdinalIgnoreCase))) return true;
    return false;
  }
}
