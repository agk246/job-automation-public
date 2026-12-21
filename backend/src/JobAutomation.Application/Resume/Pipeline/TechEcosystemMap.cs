namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Broad technology ecosystem map used to preserve adjacent skills.
/// NOTE: This is intentionally curated and extensible (not mathematically "all" tech skills).
/// </summary>
public static class TechEcosystemMap
{
  private static readonly Dictionary<string, HashSet<string>> _ecosystems =
      new(StringComparer.OrdinalIgnoreCase)
      {
        ["java"] =
        [
          "java", "j2ee", "jee", "jakarta ee", "java ee",
          "spring", "spring boot", "spring mvc", "spring webflux", "spring cloud", "spring security", "spring data", "spring batch",
          "hibernate", "jpa", "mybatis", "ibatis", "eclipselink", "openjpa",
          "maven", "gradle", "ant",
          "junit", "testng", "mockito", "assertj",
          "kafka", "activemq", "rabbitmq", "jms",
          "quarkus", "micronaut", "dropwizard", "vert.x", "helidon",
          "tomcat", "jetty", "wildfly", "jboss", "glassfish", "netty", "lombok"
        ],

        ["dotnet"] =
        [
          "c#", "f#", "vb.net", ".net", ".net core", ".net 5", ".net 6", ".net 7", ".net 8", "dotnet",
          "asp.net", "asp.net core", "mvc", "web api", "minimal api", "razor", "blazor", "signalr",
          "entity framework", "ef", "ef core", "linq", "dapper", "nhibernate",
          "wpf", "winforms", "xamarin", "maui",
          "xunit", "nunit", "mstest",
          "nuget", "msbuild", "iis", "azure functions", "azure app service", "azure service bus", "azure devops"
        ],

        ["javascript"] =
        [
          "javascript", "typescript", "ecmascript",
          "node", "node.js", "express", "nestjs", "koa", "fastify", "hapi",
          "react", "next", "next.js", "redux", "zustand", "mobx",
          "angular", "rxjs", "ngrx",
          "vue", "nuxt", "pinia", "svelte",
          "graphql", "apollo", "urql",
          "webpack", "vite", "esbuild", "rollup", "babel", "turborepo", "nx",
          "jest", "vitest", "mocha", "jasmine", "cypress", "playwright", "puppeteer",
          "npm", "yarn", "pnpm"
        ],

        ["python"] =
        [
          "python", "cpython", "pypy",
          "django", "flask", "fastapi", "pyramid", "tornado", "aiohttp",
          "sqlalchemy", "alembic", "django orm",
          "celery", "dramatiq", "rq",
          "pytest", "unittest", "behave",
          "pandas", "numpy", "scipy", "polars", "matplotlib", "seaborn",
          "scikit-learn", "xgboost", "lightgbm", "pytorch", "tensorflow", "keras",
          "jupyter", "notebook", "airflow", "prefect", "luigi",
          "pip", "poetry", "pipenv", "conda", "pydantic", "marshmallow"
        ],

        ["go"] =
        [
          "go", "golang", "gin", "echo", "fiber", "beego",
          "gorm", "sqlx", "go-kit", "grpc", "protobuf",
          "testify", "ginkgo", "go modules", "cobra", "viper"
        ],

        ["rust"] =
        [
          "rust", "actix", "actix-web", "rocket", "axum", "tokio",
          "serde", "diesel", "sqlx", "warp", "tonic",
          "cargo", "clippy", "rustfmt"
        ],

        ["php"] =
        [
          "php", "laravel", "symfony", "codeigniter", "yii",
          "composer", "phpunit", "blade", "eloquent", "doctrine", "wordpress", "drupal"
        ],

        ["ruby"] =
        [
          "ruby", "rails", "ruby on rails", "sinatra", "hanami",
          "rspec", "minitest", "bundler", "sidekiq", "active record"
        ],

        ["mobile"] =
        [
          "android", "kotlin", "java android", "jetpack compose",
          "ios", "swift", "swiftui", "objective-c",
          "react native", "flutter", "dart", "xamarin", "maui"
        ],

        ["cloud"] =
        [
          "aws", "azure", "gcp", "google cloud", "cloudflare",
          "ec2", "s3", "rds", "lambda", "ecs", "eks", "cloudwatch", "cloudfront",
          "api gateway", "eventbridge", "iam", "quicksight", "dynamodb", "sqs", "sns", "route 53",
          "azure app service", "azure functions", "azure devops", "azure service bus", "azure sql", "azure cosmos db", "azure blob",
          "gke", "cloud run", "bigquery", "pub/sub", "cloud storage", "cloud functions"
        ],

        ["devops"] =
        [
          "docker", "kubernetes", "k8s", "helm", "istio", "linkerd",
          "terraform", "pulumi", "ansible", "packer", "bicep", "cloudformation", "cdk",
          "jenkins", "github actions", "gitlab ci", "azure pipelines", "circleci", "teamcity",
          "prometheus", "grafana", "datadog", "new relic", "opentelemetry", "elk", "elasticsearch", "kibana", "logstash",
          "nginx", "apache", "traefik", "argo cd", "argocd", "vault"
        ],

        ["data"] =
        [
          "sql", "postgres", "postgresql", "mysql", "mariadb", "sql server", "oracle", "sqlite",
          "mongodb", "redis", "cassandra", "dynamodb", "neo4j", "elasticsearch", "opensearch",
          "snowflake", "redshift", "bigquery", "databricks", "synapse",
          "spark", "hadoop", "hive", "flink", "kafka", "airflow", "dbt", "ssis", "ssrs",
          "tableau", "power bi", "looker", "superset", "metabase", "excel"
        ],

        ["security"] =
        [
          "oauth", "oauth 2.0", "oidc", "openid connect", "jwt", "saml", "saml 2.0", "sso", "ldap",
          "keycloak", "auth0", "okta", "entra", "azure ad",
          "owasp", "devsecops", "vault", "snyk", "burp", "zap", "sonarqube",
          "tls", "ssl", "mfa", "2fa", "rbac", "zero trust"
        ],

        ["testing"] =
        [
          "selenium", "playwright", "cypress", "postman", "insomnia", "k6", "gatling",
          "junit", "nunit", "xunit", "pytest", "jest", "vitest", "mocha", "rspec",
          "testcontainers", "wiremock", "mockito", "tdd", "bdd"
        ]
      };

  public static HashSet<string> GetRequiredEcosystems(IEnumerable<string> jdSkills)
  {
    var required = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    foreach (var raw in jdSkills)
    {
      if (string.IsNullOrWhiteSpace(raw)) continue;
      var skill = raw.Trim();

      foreach (var (ecosystem, members) in _ecosystems)
      {
        if (members.Any(m => Matches(skill, m)))
          required.Add(ecosystem);
      }
    }

    return required;
  }

  public static bool BelongsToRequiredEcosystem(
      string skill, 
      HashSet<string> requiredEcosystems)
  {
    if (requiredEcosystems.Count == 0 || string.IsNullOrWhiteSpace(skill)) return false;
    var candidate = skill.Trim();

    foreach (var ecosystem in requiredEcosystems)
    {
      if (!_ecosystems.TryGetValue(ecosystem, out var members)) continue;
      if (members.Any(m => Matches(candidate, m))) return true;
    }

    return false;
  }

  /// <summary>
  /// Returns true when the skill is found in at least one ecosystem that is NOT in
  /// <paramref name="requiredEcosystems"/>. This identifies skills that clearly belong
  /// to a different tech domain (e.g. Angular for a Data Engineer role).
  ///
  /// Returns false when:
  ///   • The skill is in a required ecosystem (already kept by BelongsToRequiredEcosystem)
  ///   • The skill is not in any ecosystem map at all (niche/unknown — benefit of doubt)
  /// </summary>
  public static bool BelongsToAnyNonRequiredEcosystem(
      string skill,
      HashSet<string> requiredEcosystems)
  {
    if (string.IsNullOrWhiteSpace(skill)) return false;
    var candidate = skill.Trim();

    foreach (var (ecosystem, members) in _ecosystems)
    {
      if (!members.Any(m => Matches(candidate, m))) continue;
      if (!requiredEcosystems.Contains(ecosystem))
        return true;  // found in a non-required ecosystem → off-domain
    }

    // Skill not in any ecosystem map → keep (unknown/niche, benefit of doubt)
    return false;
  }

  private static bool Matches(string skill, string member) =>
      skill.Contains(member, StringComparison.OrdinalIgnoreCase)
      || member.Contains(skill, StringComparison.OrdinalIgnoreCase);
}
