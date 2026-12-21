using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;



/// <summary>
/// Step 1 — Pure function. Extracts ATS keywords from a job description.
/// No AI call — fast, deterministic, free.
/// </summary>
public static class ResumeKeywordExtractor
{




  private static readonly Dictionary<string, string> SynonymMap =
      new(StringComparer.OrdinalIgnoreCase)
      {
        // .NET
        ["dotnet"]          = ".net",
        ["dot net"]         = ".net",
        ["asp net"]         = "asp.net",
        ["webapi"]          = "web api",
        // JS
        ["nodejs"]          = "node.js",
        ["node js"]         = "node.js",
        ["js"]              = "javascript",
        ["ts"]              = "typescript",
        ["reactjs"]         = "react",
        ["react js"]        = "react",
        ["nextjs"]          = "next.js",
        ["angularjs"]       = "angular",
        // Python
        ["py"]              = "python",
        ["sklearn"]         = "scikit-learn",
        ["scikit learn"]    = "scikit-learn",
        ["pyspark"]         = "apache spark",
        // Databases
        ["postgres"]        = "postgresql",
        ["mssql"]           = "sql server",
        ["t sql"]           = "t-sql",
        ["mongo"]           = "mongodb",
        ["dynamo"]          = "dynamodb",
        ["elastic"]         = "elasticsearch",
        // Cloud
        ["k8s"]             = "kubernetes",
        ["kube"]            = "kubernetes",
        ["gke"]             = "kubernetes",
        // BI
        ["powerbi"]         = "power bi",
        ["pbi"]             = "power bi",
        // Security
        ["oauth"]           = "oauth2",
        ["openid connect"]  = "openid",
        ["sso"]             = "sso",
      };



  /// <summary>
  /// Overload that uses all structured job fields — more accurate than description alone.
  /// Parses RequiredSkills directly as an explicit keyword list + regex scan.
  /// </summary>
  public static KeywordExtractionResult Extract(JobContext ctx)
  {
    // ── Parse RequiredSkills / NiceToHaveSkills as explicit keyword lists ─
    var explicitSkills = ParseSkillsList(ctx.RequiredSkills)
      .Concat(ParseSkillsList(ctx.NiceToHaveSkills))
      .Select(Normalize)
      .Where(s => s.Length > 1)
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .ToList();

    // ── Regex scan across all text ────────────────────────────────────────
    var baseResult = Extract(ctx.CombinedText);

    // ── Also extract noun-phrases from Roles & Responsibilities ──────────
    var roleKeywords = ExtractRoleKeywords(ctx.RolesAndResponsibilities)
      .Concat(ExtractRoleKeywords(ctx.Description))
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .ToList();

    // ── Merge: explicit skills take priority, then regex, then role phrases
    var techKeywords = explicitSkills
      .Concat(baseResult.TechKeywords)
      .Concat(roleKeywords)
      .Select(Normalize)
      .Where(s => s.Length > 1)
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .OrderBy(k => k)
      .ToList();

    return new KeywordExtractionResult(techKeywords, baseResult.SoftKeywords, baseResult.ExperienceSignals);
  }

  public static KeywordExtractionResult Extract(string jobDescription)
  {
    if (string.IsNullOrWhiteSpace(jobDescription))
      return new KeywordExtractionResult([], [], []);

    // ── Hard skills: tech terms, tools, languages ─────────────────────
    var techPattern = new Regex(
  @"\b(

# languages
c#|java|python|go|golang|rust|scala|kotlin|swift|php|ruby|typescript|javascript|

# .NET ecosystem
asp\.?net(\s*core)?|\.net(\s*core)?|web\s*api|mvc|ef\s*core|entity\s*framework|mediatr|signalr|hangfire|blazor|maui|

# Java ecosystem
spring(\s*boot)?|spring\s*security|hibernate|jpa|maven|gradle|quarkus|micronaut|

# Python ecosystem
django|flask|fastapi|pandas|numpy|scikit.learn|sklearn|keras|pyspark|jupyter|streamlit|celery|pydantic|

# Node.js ecosystem
node(\.?js)?|express|nestjs|prisma|

# Frontend frameworks
react|angular|vue|next\.?js|nuxt|svelte|redux|htmx|jquery|

# Frontend styling / tooling
css|html|sass|scss|tailwind(\s*css)?|bootstrap|material.ui|chakra|webpack|vite|storybook|

# Databases — relational
sql\s*server|mysql|postgresql|oracle|sqlite|mariadb|t.sql|pl.sql|

# Databases — NoSQL / cache / search
mongodb|redis|cassandra|dynamodb|cosmos\s*db|elasticsearch|opensearch|neo4j|pinecone|memcached|

# Cloud platforms
aws|azure|gcp|firebase|cloudflare|

# AWS services
lambda|ec2|s3|rds|eks|ecs|sqs|sns|cloudwatch|cloudformation|

# Azure services
azure\s*functions|azure\s*devops|service\s*bus|

# DevOps / infrastructure
docker|kubernetes|k8s|terraform|ansible|helm|pulumi|argocd|jenkins|github\s*actions|gitlab(\s*ci)?|ci\/?cd|openshift|

# Observability
prometheus|grafana|datadog|new\s*relic|splunk|opentelemetry|kibana|elk|

# API / integration
rest|graphql|grpc|odata|

# Data engineering
apache\s*spark|spark|hadoop|airflow|dbt|snowflake|databricks|bigquery|redshift|flink|apache\s*beam|delta\s*lake|data\s*lake|data\s*warehouse|etl|ssis|ssrs|power\s*bi|tableau|looker|

# AI / ML
machine\s*learning|deep\s*learning|llm|nlp|tensorflow|pytorch|hugging\s*face|openai|langchain|semantic\s*kernel|llamaindex|rag|

# Security & Identity
oauth2?|oauth\s*2\.0|jwt|openid|oidc|openid(\s*connect)?|keycloak|okta|auth0|identity\s*server|sso|saml|saml\s*2\.0|ldap|owasp|ssl|tls|certificate|encryption|azure\s*ad|active\s*directory|entra|

# Messaging
kafka|rabbitmq|activemq|nats|

# Testing
junit|pytest|selenium|playwright|cypress|xunit|nunit|mstest|jest|mocha|vitest|testcontainers|postman|

# Mobile
react\s*native|flutter|xamarin|

# Project tools
git|jira|confluence|

)\b",
  RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace);

    var techMatches = techPattern.Matches(jobDescription)
      .Select(m => NormalizeTech(m.Value.Trim()))
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .OrderBy(k => k)
      .ToList();

    // ── Soft skills & role signals ────────────────────────────────────
    var softPattern = new Regex(
      @"\b(communication|collaboration|leadership|problem.solving|analytical|" +
      @"mentoring|stakeholder|cross.functional|detail.oriented|self.starter|" +
      @"ownership|accountability|team\s*player|critical\s*thinking|" +
      @"forecasting|budgeting|financial\s*analysis|financial\s*reporting|" +
      @"reconciliation|audit|compliance|risk\s*management|project\s*management)\b",
      RegexOptions.IgnoreCase);

    var softMatches = softPattern.Matches(jobDescription)
      .Select(m => m.Value.Trim().ToLowerInvariant())
      .Distinct()
      .ToList();

    // ── Years of experience signals ───────────────────────────────────
    var expPattern = new Regex(@"(\d+)\+?\s*years?\s*(of\s*)?(experience|exp)", RegexOptions.IgnoreCase);
    var expMatches = expPattern.Matches(jobDescription)
      .Select(m => m.Value.Trim())
      .Distinct()
      .ToList();

    return new KeywordExtractionResult(techMatches, softMatches, expMatches);
  }

  // ── Conjunctions/articles that signal a fragment, not a discrete skill ──
  private static readonly Regex ConjunctionPrefix =
      new(@"^(and|or|the|a|an|with|by|for|of|in|to|as|its|also|including|such|based)\s",
          RegexOptions.IgnoreCase | RegexOptions.Compiled);

  // ── Parse a skills field that may be comma, newline, semicolon, or bullet separated ──
  private static IEnumerable<string> ParseSkillsList(string? raw)
  {
    if (string.IsNullOrWhiteSpace(raw)) yield break;

    // Split on common delimiters: newline, comma, semicolon, bullet characters
    var parts = Regex.Split(raw, @"[\n\r,;•·\-–—]+");
    foreach (var part in parts)
    {
      // Remove leading/trailing noise chars and numbers like "1." "•" etc.
      var cleaned = Regex.Replace(part.Trim(), @"^[\d\.\)\s]+", "").Trim();

      // Reject sentence fragments (too long, starts with conjunction, ends with period)
      if (cleaned.Length < 2 || cleaned.Length > 60)
        continue;
      // Must start with a letter — rejects time-like artefacts ":05 AM", "3rd party", etc.
      if (!char.IsLetter(cleaned[0]))
        continue;
      if (ConjunctionPrefix.IsMatch(cleaned))
        continue;
      if (cleaned.EndsWith('.'))
        continue;
      // Reject if it looks like a sentence (more than 5 words)
      if (cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 5)
        continue;

      yield return cleaned;
    }
  }

  // ── Extract meaningful 1-3 word phrases from roles/description text ──
  private static IEnumerable<string> ExtractRoleKeywords(string? text)
  {
    if (string.IsNullOrWhiteSpace(text)) yield break;

    // Look for capitalized phrases or known domain nouns (2-4 words max)
    var phrasePattern = new Regex(
      @"\b([A-Z][a-zA-Z]+(?:\s+[A-Z][a-zA-Z]+){0,3})\b");

    // Also look for words following "experience in/with", "knowledge of", "proficient in"
    var requirePattern = new Regex(
      @"(?:experience\s+(?:in|with)|knowledge\s+of|proficient\s+in|expertise\s+in|skilled\s+in|" +
      @"familiarity\s+with|background\s+in)\s+([^,\.\n;]{3,60})",
      RegexOptions.IgnoreCase);

    foreach (Match m in requirePattern.Matches(text))
    {
      // Split on " and "/" or " to separate compound lists: "experience in Java and Spring Boot"
      // → yield "Java" and "Spring Boot" individually instead of the whole clause
      var subPhrases = Regex.Split(m.Groups[1].Value, @"\s+(?:and|or)\s+", RegexOptions.IgnoreCase);
      foreach (var sub in subPhrases)
      {
        var phrase = Normalize(sub.Trim().TrimEnd('.'));
        if (phrase.Length < 2 || phrase.Length > 50)
          continue;
        if (ConjunctionPrefix.IsMatch(phrase))
          continue;
        // Reject plain sentences (more than 5 words)
        if (phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 5)
          continue;
        yield return phrase;
      }
    }
  }

  private static string Normalize(string s) =>
    Regex.Replace(s.Trim(), @"\s+", " ");

  private static string NormalizeTech(string raw) => raw.ToLowerInvariant() switch
  {
    // Casing that TitleCase gets wrong
    "c#"             => "C#",
    ".net"           => ".NET",
    ".net core"      => ".NET Core",
    "asp.net"        => "ASP.NET",
    "asp.net core"   => "ASP.NET Core",
    "ef core"        => "EF Core",
    "pl/sql"         => "PL/SQL",
    "t-sql"          => "T-SQL",
    "oaf"            => "OAF",
    "ebs"            => "Oracle EBS",
    "r12"            => "Oracle EBS R12",
    "aws"            => "AWS",
    "gcp"            => "GCP",
    "gke"            => "GKE",
    "eks"            => "EKS",
    "ecs"            => "ECS",
    "ec2"            => "EC2",
    "s3"             => "S3",
    "rds"            => "RDS",
    "sqs"            => "SQS",
    "sns"            => "SNS",
    "ci/cd"          => "CI/CD",
    "ci-cd"          => "CI/CD",
    "k8s"            => "Kubernetes",
    "rest"           => "REST",
    "sql"            => "SQL",
    "css"            => "CSS",
    "html"           => "HTML",
    "sass"           => "Sass",
    "scss"           => "Sass/SCSS",
    "jwt"            => "JWT",
    "sso"            => "SSO",
    "saml"           => "SAML",
    "ldap"           => "LDAP",
    "oauth2"         => "OAuth2",
    "oauth"          => "OAuth2",
    "openid"         => "OpenID Connect",
    "openid connect" => "OpenID Connect",
    "owasp"          => "OWASP",
    "ssl"            => "SSL/TLS",
    "tls"            => "SSL/TLS",
    "llm"            => "LLM",
    "nlp"            => "NLP",
    "rag"            => "RAG",
    "etl"            => "ETL",
    "ssis"           => "SSIS",
    "ssrs"           => "SSRS",
    "dbt"            => "dbt",
    "elk"            => "ELK Stack",
    "grpc"           => "gRPC",
    "ml"             => "Machine Learning",
    "ai"             => "AI",
    _                => System.Globalization.CultureInfo.InvariantCulture
                            .TextInfo.ToTitleCase(raw.ToLowerInvariant())
  };
}

public record KeywordExtractionResult(
  List<string> TechKeywords,
  List<string> SoftKeywords,
  List<string> ExperienceSignals);
