namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Deterministic, zero-AI category classification.
/// Used by both:
///   • SemanticKernelAIService — fallback when AI call fails
///   • SkillLearningRepository — assign category on every skill save
///
/// AI classification (ClassifySkillsAsync) is more accurate; this provides
/// an instant best-guess until the AI result arrives and overwrites it.
/// </summary>
public static class SkillCategoryGuesser
{
  public static SkillCategory Guess(string skill)
  {
    var l = skill.ToLowerInvariant();

    if (l is "c#" or "java" or "python" or "go" or "golang" or "typescript"
           or "javascript" or "kotlin" or "scala" or "rust" or "php"
           or "ruby" or "swift" or "dart" or "r" or "perl" or "groovy"
           or "yaml" or "sql")
      return SkillCategory.Language;

    if (l.ContainsAny("react", "angular", "vue", "spring", "django", "flask",
        "fastapi", "asp.net", ".net", "express", "nestjs", "laravel",
        "rails", "blazor", "quarkus", "micronaut", "tailwind", "bootstrap",
        "material ui", "sass", "scss", "webpack", "vite", "htmx", "jquery",
        "node.js", "nodejs", "next.js", "nextjs", "nuxt", "svelte",
        // ORM / data-access frameworks
        "hibernate", "jpa", "orm", "entity framework", "ef core", "mybatis",
        "sequelize", "typeorm", "prisma", "sqlalchemy", "dapper",
        // API / integration frameworks
        "restful", "rest api", "grpc", "graphql", "openapi", "swagger",
        // Messaging client frameworks
        "spring integration", "masstransit"))
      return SkillCategory.Framework;

    if (l.ContainsAny("sql", "postgres", "mysql", "oracle", "mongo", "redis",
        "cosmos", "cassandra", "dynamodb", "sqlite", "elasticsearch", "opensearch",
        "neo4j", "pinecone", "mariadb", "memcached", "cockroachdb", "planetscale"))
      return SkillCategory.Database;

    if (l.ContainsAny("aws", "azure", "gcp", "firebase", "ec2", "s3", "rds",
        "eks", "ecs", "lambda", "cloudwatch", "cloudformation", "cloudflare",
        "digital ocean", "linode", "heroku",
        "msk", "event hubs", "event hub", "aks", "data lake gen2", "adls gen2",
        "quicksight", "route 53", "route53", "cloudfront", "cognito",
        "step functions", "elastic beanstalk", "secrets manager",
        "azure ad", "entra id", "azure blob", "azure sql"))
      return SkillCategory.Cloud;

    if (l.ContainsAny("docker", "kubernetes", "k8s", "terraform", "jenkins",
        "ci/cd", "ansible", "helm", "argocd", "prometheus", "grafana", "datadog",
        "new relic", "opentelemetry", "splunk", "pulumi", "gitlab ci",
        "github actions", "devops", "gitops", "elk",
        "maven", "gradle", "make", "cmake", "pip", "poetry", "nuget", "cargo",
        "azure devops", "azure pipelines", "circleci", "bamboo",
        "vagrant", "packer", "chef", "puppet", "saltstack"))
      return SkillCategory.DevOps;

    if (l.ContainsAny("openai", "llm", "tensorflow", "pytorch", "scikit",
        "keras", "nlp", "bert", "gpt", "langchain", "semantic kernel",
        "llamaindex", "hugging face", "rag", "deep learning", "generative ai",
        "machine learning", "computer vision", "diffusion"))
      return SkillCategory.AI;

    if (l.ContainsAny("spark", "airflow", "dbt", "databricks", "snowflake",
        "bigquery", "redshift", "flink", "beam", "delta lake", "data lake",
        "data warehouse", "etl", "ssis", "ssrs", "power bi", "tableau",
        "looker", "pandas", "numpy", "pyspark", "jupyter", "prefect", "fivetran",
        "dbt core", "great expectations",
        "apache flink", "kafka streams", "kafka connect",
        "apache nifi", "nifi", "apache iceberg", "iceberg",
        "apache hudi", "hudi", "trino", "presto", "hive", "pig",
        "hdfs", "hadoop", "data lakehouse"))
      return SkillCategory.DataEngineering;

    if (l.ContainsAny("oauth", "jwt", "openid", "keycloak", "auth0", "sso",
        "saml", "ldap", "owasp", "ssl", "tls", "devsecops", "snyk",
        "vault", "identity server", "penetration", "appsec", "zap", "burp",
        "rbac", "kafka acl", "kafka acls", "acl", "mtls", "mutual tls"))
      return SkillCategory.Security;

    if (l.ContainsAny("kafka", "rabbitmq", "service bus", "sqs", "sns",
        "nats", "activemq", "pubsub", "event hub", "kinesis", "pulsar",
        "ibm mq", "jms", "msmq", "solace"))
      return SkillCategory.Messaging;

    if (l.ContainsAny("selenium", "playwright", "cypress", "jest", "junit",
        "nunit", "xunit", "pytest", "mocha", "vitest", "testcontainers",
        "postman", "insomnia", "k6", "gatling", "appium", "detox"))
      return SkillCategory.Testing;

    if (l.ContainsAny("microservice", "cqrs", "ddd", "clean architecture",
        "event sourcing", "hexagonal", "solid", "grpc", "graphql", "rest api",
        "serverless", "saga", "api gateway", "service mesh", "event-driven"))
      return SkillCategory.Architecture;

    if (l.ContainsAny("git", "jira", "confluence", "figma", "notion", "trello",
        "swagger", "openapi", "intellij", "vs code", "storybook", "nx", "turborepo"))
      return SkillCategory.Tool;

    if (l is "linux" or "unix" or "linux/unix" or "unix/linux" or "windows" or "macos" or "mac os"
           or "ubuntu" or "debian" or "centos" or "rhel" or "fedora" or "alpine"
           or "windows server" or "android" or "ios"
        || l.ContainsAny("linux/unix", "unix/linux"))
      return SkillCategory.OperatingSystem;

    if (l is "communication" or "leadership" or "teamwork" or "collaboration"
           or "problem-solving" or "problem solving" or "analytical" or "adaptability"
           or "mentoring" or "mentorship" or "coaching" or "proactive" or "autonomy"
           or "work ethic" or "creativity" or "initiative" or "ownership"
           or "independence" or "collaborative" or "responsibility" or "accountability"
           or "resilience" or "patience" or "curiosity" or "diligence" or "integrity"
        || l.ContainsAny(
          "communication", "interpersonal", "time management",
          "teamwork", "collaboration", "leadership", "problem solving", "problem-solving",
          "critical thinking", "adaptability", "presentation", "negotiation",
          "conflict resolution", "attention to detail", "organizational",
          "multitask", "self-motivated", "proactive", "fast learner",
          "analytical thinking", "creative thinking", "empathy", "mentoring",
          "stakeholder", "customer focus", "active listening", "written communication",
          "verbal communication", "emotional intelligence", "work ethic",
          // Capability phrases commonly found in JDs
          "work under pressure", "working under pressure", "under pressure",
          "sense of urgency", "sense of ownership", "sense of responsibility",
          "ability to manage", "ability to work", "ability to lead",
          "prioritizing", "prioritising", "project prioriti",
          "team player", "self-starter", "results-driven", "results oriented",
          "detail-oriented", "detail oriented", "deadline-driven",
          "cross-functional", "stakeholder management", "people management",
          "conflict management", "change management", "performance management",
          "continuous learning", "continuous improvement", "growth mindset",
          "decision making", "decision-making", "risk management",
          "ownership and responsibility", "deliver results", "drive results",
          "lead project", "lead delivery", "project delivery",
          "manage teams", "manage stakeholders", "manage priorities",
          "influence without authority", "take initiative",
          "fast-paced environment", "ambiguous environment", "handle ambiguity"))
      return SkillCategory.SoftSkill;

    return SkillCategory.Other;
  }

  /// <summary>Category name string from a skill string — avoids importing SkillCategory enum downstream.</summary>
  public static string GuessName(string skill) => Guess(skill).ToString();
}
