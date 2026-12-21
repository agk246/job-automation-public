namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Transferability dictionary: job-required skill → known resume equivalents.
/// Used by ResumeSkillMapper (step 3 in the classification waterfall) to classify
/// PARTIAL matches when no direct or alias hit exists.
///
/// Key   = normalised job requirement (OrdinalIgnoreCase)
/// Value = resume terms that qualify as a transferable equivalent
///
/// 80+ mappings covering:
///   Frontend · Backend languages · .NET ecosystem · Java ecosystem
///   Python ecosystem · Databases · Cloud · AI/ML · Data/Analytics
///   DevOps · Messaging · Architecture · Testing · Security · Mobile
///   Project/Process · ERP/Enterprise · Finance domain
/// </summary>
public static class TransferabilityMap
{
  public static readonly Dictionary<string, string[]> Equivalences =
    new(StringComparer.OrdinalIgnoreCase)
    {
      // ── Frontend frameworks ────────────────────────────────────────────
      ["react"]            = ["angular", "vue", "svelte", "javascript", "typescript", "spa", "component", "frontend", "next.js"],
      ["angular"]          = ["react", "vue", "javascript", "typescript", "spa", "component", "angularjs", "rxjs"],
      ["vue"]              = ["angular", "react", "javascript", "typescript", "spa", "component", "nuxt"],
      ["next.js"]          = ["react", "angular", "ssr", "node", "javascript", "nuxt"],
      ["nuxt"]             = ["next.js", "vue", "ssr", "javascript"],
      ["svelte"]           = ["react", "angular", "vue", "javascript", "frontend"],
      ["blazor"]           = ["angular", "react", "spa", "c#", "frontend", "wasm"],
      ["htmx"]             = ["javascript", "frontend", "ajax", "jquery"],
      ["jquery"]           = ["javascript", "typescript", "frontend", "ajax"],

      // ── Frontend styling / build tooling ──────────────────────────────
      ["css"]              = ["sass", "scss", "tailwind", "bootstrap", "material ui", "styled components", "frontend"],
      ["sass"]             = ["css", "scss", "styling", "frontend", "tailwind"],
      ["scss"]             = ["css", "sass", "styling", "frontend"],
      ["tailwind css"]     = ["css", "bootstrap", "material ui", "styling", "react", "frontend"],
      ["bootstrap"]        = ["tailwind css", "css", "material ui", "styling", "frontend"],
      ["material ui"]      = ["tailwind css", "bootstrap", "css", "react", "angular material", "frontend"],
      ["storybook"]        = ["component library", "frontend", "react", "angular", "design system"],
      ["webpack"]          = ["vite", "rollup", "bundler", "frontend", "javascript"],
      ["vite"]             = ["webpack", "rollup", "bundler", "frontend", "javascript"],

      // ── Backend languages ──────────────────────────────────────────────
      ["python"]           = ["c#", ".net", "java", "scripting", "automation", "powershell", "linq", "ruby"],
      ["java"]             = ["c#", ".net", "scala", "kotlin", "spring", "jvm"],
      ["go"]               = ["c#", ".net", "microservices", "api", "concurrent", "rust"],
      ["rust"]             = ["c#", "go", "systems programming", "concurrent", "performance"],
      ["ruby"]             = ["python", "c#", "scripting", "rails", "sinatra"],
      ["php"]              = ["python", "javascript", "laravel", "symfony", "backend"],
      ["scala"]            = ["java", "c#", "functional", "jvm", "akka"],
      ["kotlin"]           = ["java", "c#", "android", "jvm", "spring"],
      ["elixir"]           = ["erlang", "functional", "concurrent", "phoenix", "backend"],

      // ── .NET ecosystem ─────────────────────────────────────────────────
      ["asp.net core"]     = [".net core", "web api", "mvc", "c#", "asp.net"],
      ["asp.net"]          = [".net core", "web api", "mvc", "c#", "asp.net core"],
      [".net core"]        = ["asp.net", "asp.net core", "web api", "c#", ".net"],
      [".net"]             = ["asp.net core", ".net core", "c#", "web api"],
      ["web api"]          = ["rest api", "api", ".net core", "c#", "endpoint", "minimal api"],
      ["minimal api"]      = ["web api", "asp.net core", "rest api", "c#"],
      ["ef core"]          = ["entity framework", "orm", "sql", "linq", "database", "dapper"],
      ["entity framework"] = ["ef core", "orm", "sql", "linq", "dapper", "ado.net"],
      ["dapper"]           = ["entity framework", "ef core", "orm", "sql", "ado.net", "micro-orm"],
      ["mediatr"]          = ["cqrs", "mediator", "command pattern", "clean architecture"],
      ["signalr"]          = ["websocket", "real-time", "socket.io", "push notification"],
      ["hangfire"]         = ["quartz", "background jobs", "scheduler", "worker service"],

      // ── Java ecosystem ─────────────────────────────────────────────────
      ["spring boot"]      = ["spring", "java", "microservices", "rest api", "spring mvc", "j2ee", "java ee"],
      ["spring"]           = ["spring boot", "java", "mvc", "dependency injection", "j2ee"],
      ["spring security"]  = ["oauth2", "jwt", "authentication", "authorization", "security"],
      ["hibernate"]        = ["jpa", "orm", "entity framework", "database", "sql"],
      ["jpa"]              = ["hibernate", "orm", "entity framework", "database"],
      ["maven"]            = ["gradle", "build tool", "dependency management", "nuget"],
      ["gradle"]           = ["maven", "build tool", "dependency management"],
      ["quarkus"]          = ["spring boot", "micronaut", "java", "microservices", "j2ee"],
      ["micronaut"]        = ["spring boot", "quarkus", "java", "microservices"],
      // ── Java Enterprise (J2EE / Java EE / Jakarta EE) ─────────────────
      // J2EE is the old brand; Java EE is the middle name; Jakarta EE is the current name.
      // Spring Boot is the dominant modern implementation — any Spring/Java developer has J2EE skills.
      ["j2ee"]             = ["java", "spring", "spring boot", "jakarta ee", "java ee",
                               "hibernate", "jpa", "ejb", "servlet", "jsp", "jms",
                               "jax-rs", "cdi", "java enterprise"],
      ["java ee"]          = ["java", "spring", "spring boot", "j2ee", "jakarta ee",
                               "hibernate", "jpa", "ejb", "servlet", "jms"],
      ["jakarta ee"]       = ["java", "spring", "spring boot", "java ee", "j2ee",
                               "hibernate", "jpa", "microprofile"],
      ["ejb"]              = ["spring", "spring boot", "java", "j2ee", "java ee", "dependency injection"],
      ["jms"]              = ["rabbitmq", "kafka", "messaging", "activemq", "ibm mq", "java messaging"],
      ["ibm mq"]           = ["rabbitmq", "kafka", "jms", "messaging", "mq", "activemq"],
      ["servlet"]          = ["java", "spring mvc", "j2ee", "tomcat", "http", "web"],
      ["jsp"]              = ["java", "thymeleaf", "spring mvc", "template engine", "j2ee"],
      ["jax-rs"]           = ["rest api", "spring mvc", "java", "jersey", "restful", "j2ee"],
      ["jdbc"]             = ["jpa", "hibernate", "database", "sql", "connection pool", "datasource"],
      ["tomcat"]           = ["spring boot", "java", "servlet", "web server", "embedded server"],
      ["jboss"]            = ["spring boot", "java", "j2ee", "wildfly", "application server"],
      ["wildfly"]          = ["jboss", "spring boot", "java", "j2ee", "application server"],
      ["weblogic"]         = ["jboss", "spring boot", "java", "j2ee", "application server"],

      // ── Python ecosystem ───────────────────────────────────────────────
      ["fastapi"]          = ["flask", "django", "python", "rest api", "async"],
      ["flask"]            = ["fastapi", "django", "python", "rest api", "web framework"],
      ["django"]           = ["flask", "fastapi", "python", "mvc", "orm"],
      ["sqlalchemy"]       = ["entity framework", "hibernate", "orm", "python", "database"],
      ["celery"]           = ["rabbitmq", "background jobs", "task queue", "worker"],
      ["pydantic"]         = ["data validation", "serialization", "dto", "schema"],
      ["pandas"]           = ["data analysis", "python", "numpy", "data engineering", "etl", "dataframe"],
      ["numpy"]            = ["pandas", "python", "data analysis", "scientific computing", "machine learning"],
      ["scikit-learn"]     = ["machine learning", "python", "ml", "tensorflow", "pytorch", "data science"],
      ["keras"]            = ["tensorflow", "pytorch", "deep learning", "ml", "python"],
      ["pyspark"]          = ["apache spark", "python", "data engineering", "etl", "databricks"],
      ["jupyter"]          = ["python", "data science", "notebook", "analytics", "data engineering"],
      ["streamlit"]        = ["python", "dashboard", "data visualization", "web app", "analytics"],

      // ── Node.js ecosystem ──────────────────────────────────────────────
      ["node.js"]          = ["c#", ".net core", "express", "typescript", "javascript", "backend"],
      ["express"]          = ["fastapi", "flask", "node.js", "rest api", "backend"],
      ["nestjs"]           = ["asp.net core", "node.js", "typescript", "backend", "microservices"],
      ["prisma"]           = ["entity framework", "orm", "database", "node.js", "typescript"],

      // ── Databases — relational ─────────────────────────────────────────
      ["postgresql"]       = ["sql server", "sql", "mssql", "mysql", "tsql", "database", "rdbms", "oracle"],
      ["mysql"]            = ["sql server", "postgresql", "mssql", "database", "rdbms", "mariadb"],
      ["sql server"]       = ["postgresql", "mysql", "oracle", "mssql", "tsql", "rdbms"],
      ["oracle"]           = ["sql server", "postgresql", "pl/sql", "database", "rdbms", "oracle ebs"],
      ["mariadb"]          = ["mysql", "postgresql", "database", "rdbms"],
      ["sqlite"]           = ["postgresql", "mysql", "database", "embedded db"],

      // ── Databases — NoSQL / Cache / Search ────────────────────────────
      ["mongodb"]          = ["nosql", "cosmos db", "document db", "database", "json", "dynamodb"],
      ["cosmos db"]        = ["mongodb", "nosql", "azure", "document db", "dynamodb"],
      ["dynamodb"]         = ["mongodb", "cosmos db", "nosql", "aws", "document db"],
      ["redis"]            = ["cache", "in-memory", "nosql", "memcached", "caching", "distributed cache"],
      ["memcached"]        = ["redis", "cache", "in-memory", "caching"],
      ["elasticsearch"]    = ["search", "opensearch", "full-text", "logging", "kibana", "solr"],
      ["opensearch"]       = ["elasticsearch", "search", "full-text", "logging"],
      ["cassandra"]        = ["nosql", "wide-column", "distributed", "database", "scylladb"],
      ["neo4j"]            = ["graph database", "nosql", "database", "arangodb"],
      ["pinecone"]         = ["vector database", "embeddings", "rag", "similarity search", "weaviate"],

      // ── Cloud providers ────────────────────────────────────────────────
      ["aws"]              = ["azure", "gcp", "cloud", "terraform", "lambda", "ec2", "s3", "eks", "ecs"],
      ["azure"]            = ["aws", "gcp", "cloud", "microsoft", "azure devops", "azure functions", "aks"],
      ["gcp"]              = ["aws", "azure", "cloud", "kubernetes", "bigquery", "firebase", "gke"],
      ["firebase"]         = ["azure", "aws", "nosql", "real-time database", "auth"],
      ["aws lambda"]       = ["azure functions", "gcp cloud functions", "serverless", "faas"],
      ["azure functions"]  = ["aws lambda", "serverless", "faas", "event-driven"],
      ["cloudflare"]       = ["cdn", "edge computing", "networking", "cloud"],

      // ── AWS services ──────────────────────────────────────────────────
      ["ec2"]              = ["aws", "virtual machine", "cloud compute", "vm", "azure vm", "gcp compute"],
      ["s3"]               = ["aws", "blob storage", "azure blob", "gcs", "object storage", "cloud storage"],
      ["rds"]              = ["aws", "sql server", "postgresql", "mysql", "managed database"],
      ["eks"]              = ["kubernetes", "aws", "aks", "gke", "container orchestration"],
      ["ecs"]              = ["docker", "aws", "container", "fargate", "kubernetes"],
      ["sqs"]              = ["messaging", "queue", "kafka", "rabbitmq", "aws"],
      ["sns"]              = ["messaging", "pub-sub", "aws", "notifications", "kafka"],
      ["cloudwatch"]       = ["monitoring", "logging", "observability", "datadog", "prometheus"],
      ["cloudformation"]   = ["terraform", "iac", "infrastructure", "aws", "bicep"],

      // ── Azure services ────────────────────────────────────────────────
      ["azure devops"]     = ["github actions", "jenkins", "ci/cd", "devops", "pipelines", "tfs"],
      ["azure kubernetes service"] = ["kubernetes", "aws", "eks", "gke", "container orchestration"],
      ["azure blob storage"] = ["s3", "gcs", "object storage", "cloud storage", "azure"],
      ["azure sql"]        = ["sql server", "rds", "cloud database", "azure"],
      ["cosmos db"]        = ["mongodb", "nosql", "azure", "document db", "dynamodb"],

      // ── AI / ML / LLM ─────────────────────────────────────────────────
      ["llm"]              = ["openai", "semantic kernel", "gpt", "ai", "claude", "language model", "generative ai"],
      ["openai"]           = ["semantic kernel", "llm", "gpt", "ai service", "claude", "azure openai"],
      ["azure openai"]     = ["openai", "llm", "gpt", "semantic kernel", "ai"],
      ["semantic kernel"]  = ["openai", "llm", "ai service", "langchain", "llamaindex"],
      ["langchain"]        = ["semantic kernel", "openai", "llm", "llamaindex"],
      ["llamaindex"]       = ["langchain", "semantic kernel", "rag", "llm"],
      ["rag"]              = ["semantic kernel", "vector search", "embeddings", "llm", "langchain"],
      ["machine learning"] = ["ml", "ai", "data science", "tensorflow", "pytorch", "sklearn"],
      ["tensorflow"]       = ["pytorch", "keras", "ml", "deep learning", "ai"],
      ["pytorch"]          = ["tensorflow", "keras", "ml", "deep learning", "ai"],
      ["hugging face"]     = ["transformers", "llm", "nlp", "ml", "pytorch"],
      ["vector database"]  = ["pinecone", "embeddings", "rag", "similarity search", "weaviate"],

      // ── Data / Analytics ──────────────────────────────────────────────
      ["power bi"]         = ["tableau", "looker", "qlik", "data visualization", "dashboard", "ssrs", "reporting"],
      ["tableau"]          = ["power bi", "looker", "data visualization", "dashboard", "reporting"],
      ["looker"]           = ["power bi", "tableau", "data visualization", "dashboard"],
      ["apache spark"]     = ["hadoop", "data pipeline", "etl", "databricks", "pyspark", "flink"],
      ["databricks"]       = ["spark", "azure", "data engineering", "etl", "delta lake", "pyspark"],
      ["dbt"]              = ["etl", "data pipeline", "sql", "data engineering", "transformation"],
      ["airflow"]          = ["etl", "data pipeline", "orchestration", "workflow", "scheduling", "prefect"],
      ["etl"]              = ["data pipeline", "ssis", "integration", "transformation", "ingestion", "airflow", "dbt"],
      ["ssis"]             = ["etl", "data pipeline", "integration", "sql server"],
      ["ssrs"]             = ["power bi", "reporting", "crystal reports", "data visualization"],
      ["bigquery"]         = ["redshift", "snowflake", "data warehouse", "sql", "gcp"],
      ["snowflake"]        = ["bigquery", "redshift", "data warehouse", "sql"],
      ["redshift"]         = ["bigquery", "snowflake", "data warehouse", "sql", "aws"],
      ["apache flink"]     = ["spark", "kafka", "data streaming", "etl", "data engineering"],
      ["apache beam"]      = ["spark", "flink", "dataflow", "etl", "data pipeline"],
      ["delta lake"]       = ["databricks", "data lake", "spark", "data engineering"],
      ["data warehouse"]   = ["snowflake", "bigquery", "redshift", "sql", "data engineering"],
      ["data lake"]        = ["s3", "adls", "databricks", "delta lake", "data engineering"],
      ["prefect"]          = ["airflow", "orchestration", "data pipeline", "workflow"],

      // ── DevOps / Infrastructure ────────────────────────────────────────
      ["kubernetes"]       = ["docker", "container", "orchestration", "k8s", "devops", "helm", "openshift"],
      ["docker"]           = ["container", "kubernetes", "devops", "virtualization", "compose", "podman"],
      ["terraform"]        = ["iac", "infrastructure", "ansible", "pulumi", "bicep", "cloud", "devops"],
      ["ansible"]          = ["terraform", "iac", "devops", "automation", "configuration", "puppet"],
      ["helm"]             = ["kubernetes", "k8s", "container", "devops", "kustomize"],
      ["jenkins"]          = ["ci/cd", "github actions", "azure devops", "devops", "pipeline", "teamcity"],
      ["github actions"]   = ["ci/cd", "jenkins", "azure devops", "devops", "gitlab ci"],
      ["gitlab ci"]        = ["github actions", "jenkins", "ci/cd", "devops", "pipeline"],
      ["azure devops"]     = ["github actions", "jenkins", "ci/cd", "devops", "tfs", "pipelines"],
      ["argocd"]           = ["gitops", "kubernetes", "ci/cd", "flux", "devops"],
      ["prometheus"]       = ["monitoring", "grafana", "observability", "metrics", "datadog"],
      ["grafana"]          = ["prometheus", "monitoring", "observability", "kibana", "datadog"],
      ["datadog"]          = ["prometheus", "grafana", "new relic", "monitoring", "observability"],
      ["nginx"]            = ["api gateway", "reverse proxy", "load balancer", "iis", "traefik"],
      ["pulumi"]           = ["terraform", "iac", "infrastructure", "devops"],

      // ── Messaging / Event streaming ────────────────────────────────────
      ["kafka"]            = ["rabbitmq", "azure service bus", "event hub", "messaging", "pub-sub", "event-driven", "nats"],
      ["rabbitmq"]         = ["kafka", "azure service bus", "messaging", "pub-sub", "mq", "activemq"],
      ["azure service bus"] = ["kafka", "rabbitmq", "messaging", "event hub", "pub-sub"],
      ["aws sqs"]          = ["rabbitmq", "kafka", "messaging", "pub-sub", "queue"],
      ["nats"]             = ["kafka", "rabbitmq", "messaging", "pub-sub", "event-driven"],
      ["activemq"]         = ["rabbitmq", "kafka", "messaging", "jms", "mq"],

      // ── Architecture / Design patterns ────────────────────────────────
      ["microservices"]    = ["soa", "distributed systems", "api gateway", "service mesh", "clean architecture"],
      ["clean architecture"] = ["onion architecture", "hexagonal", "solid", "ddd", "cqrs", "separation of concerns"],
      ["cqrs"]             = ["mediatr", "event sourcing", "command pattern", "clean architecture", "mediator"],
      ["ddd"]              = ["domain-driven design", "clean architecture", "bounded context", "aggregate", "value object"],
      ["event sourcing"]   = ["cqrs", "event-driven", "domain events", "mediatr", "outbox pattern"],
      ["graphql"]          = ["rest api", "api", "odata", "query language", "hasura"],
      ["grpc"]             = ["rest api", "protobuf", "microservices", "rpc", "thrift"],
      ["rest api"]         = ["graphql", "grpc", "web api", "odata", "restful"],
      ["api gateway"]      = ["nginx", "kong", "ocelot", "reverse proxy", "microservices"],
      ["service mesh"]     = ["istio", "linkerd", "microservices", "kubernetes"],
      ["outbox pattern"]   = ["event sourcing", "saga", "eventual consistency", "cqrs"],
      ["saga pattern"]     = ["distributed transactions", "outbox", "event-driven", "microservices"],

      // ── Testing ────────────────────────────────────────────────────────
      ["xunit"]            = ["nunit", "mstest", "unit testing", "tdd", "bdd", "jest"],
      ["nunit"]            = ["xunit", "mstest", "unit testing", "tdd"],
      ["mstest"]           = ["xunit", "nunit", "unit testing", "tdd"],
      ["jest"]             = ["jasmine", "mocha", "vitest", "xunit", "javascript testing"],
      ["pytest"]           = ["unittest", "python testing", "tdd", "bdd"],
      ["cypress"]          = ["playwright", "selenium", "e2e", "testing", "automation"],
      ["playwright"]       = ["cypress", "selenium", "e2e", "testing", "automation"],
      ["selenium"]         = ["playwright", "cypress", "e2e", "automation", "ui test"],
      ["postman"]          = ["swagger", "api testing", "rest client", "insomnia"],
      ["moq"]              = ["nsubstitute", "fakeiteasy", "mocking", "unit testing"],
      ["testcontainers"]   = ["docker", "integration testing", "database testing"],

      // ── Security ──────────────────────────────────────────────────────
      ["oauth2"]           = ["openid connect", "oidc", "jwt", "authentication", "identity server", "keycloak", "sso", "saml", "okta", "azure ad"],
      ["oauth 2.0"]        = ["openid connect", "oidc", "jwt", "authentication", "oauth2", "identity", "sso"],
      ["jwt"]              = ["oauth2", "oauth 2.0", "authentication", "bearer token", "session", "identity", "openid", "oidc"],
      ["openid connect"]   = ["oauth2", "oidc", "jwt", "authentication", "identity", "keycloak", "sso"],
      ["oidc"]             = ["openid connect", "oauth2", "jwt", "authentication", "identity", "sso"],
      ["identity server"]  = ["keycloak", "auth0", "okta", "oauth2", "openid connect", "sso"],
      ["keycloak"]         = ["identity server", "auth0", "okta", "oauth2", "openid connect", "sso", "ldap"],
      ["auth0"]            = ["keycloak", "identity server", "okta", "oauth2", "openid connect", "sso"],
      ["okta"]             = ["auth0", "keycloak", "identity server", "oauth2", "saml 2.0", "sso", "azure ad"],
      ["azure ad"]         = ["okta", "active directory", "entra", "oauth2", "saml 2.0", "sso", "identity"],
      ["entra"]            = ["azure ad", "microsoft entra", "active directory", "identity", "sso"],
      ["active directory"] = ["azure ad", "ldap", "sso", "enterprise auth", "identity"],
      ["sso"]              = ["oauth2", "openid connect", "saml", "ldap", "keycloak", "identity", "okta", "azure ad"],
      ["saml"]             = ["saml 2.0", "sso", "oauth2", "ldap", "identity", "enterprise auth", "okta"],
      ["saml 2.0"]         = ["saml", "sso", "oauth2", "okta", "azure ad", "enterprise auth"],
      ["ldap"]             = ["active directory", "azure ad", "sso", "enterprise auth", "identity", "saml"],
      ["ssl/tls"]          = ["https", "certificate", "security", "encryption", "tls"],
      ["owasp"]            = ["security", "penetration testing", "vulnerability", "appsec", "devsecops"],
      ["devsecops"]        = ["owasp", "security", "devops", "vulnerability scanning", "snyk"],
      ["snyk"]             = ["devsecops", "vulnerability scanning", "security", "owasp"],
      ["vault"]            = ["secrets management", "hashicorp", "security", "encryption"],

      // ── Mobile ────────────────────────────────────────────────────────
      ["react native"]     = ["flutter", "xamarin", "ionic", "mobile", "cross-platform"],
      ["flutter"]          = ["react native", "dart", "mobile", "cross-platform"],
      ["xamarin"]          = ["react native", ".net", "maui", "mobile", "c#"],
      ["maui"]             = ["xamarin", ".net", "c#", "cross-platform", "mobile"],
      ["swift"]            = ["kotlin", "ios", "mobile", "objective-c"],
      ["kotlin android"]   = ["swift", "java android", "mobile", "android"],

      // ── ERP / Enterprise ──────────────────────────────────────────────
      ["oracle ebs"]       = ["sap", "erp", "oracle", "financial modules", "r12"],
      ["sap"]              = ["oracle ebs", "erp", "business process", "enterprise"],
      ["salesforce"]       = ["crm", "dynamics 365", "salesforce apex", "enterprise"],
      ["dynamics 365"]     = ["salesforce", "crm", "erp", "microsoft", "power platform"],
      ["sharepoint"]       = ["cms", "document management", "microsoft", "collaboration"],
      ["power platform"]   = ["dynamics 365", "power automate", "power apps", "microsoft"],

      // ── Finance domain ────────────────────────────────────────────────
      ["financial reporting"] = ["accounting", "reconciliation", "gaap", "ifrs", "power bi"],
      ["reconciliation"]   = ["accounting", "financial reporting", "audit", "gaap"],
      ["accounts payable"] = ["accounting", "erp", "oracle finance", "invoice processing"],
      ["accounts receivable"] = ["accounting", "erp", "billing", "collections"],

      // ── Project / Process ──────────────────────────────────────────────
      ["scrum"]            = ["agile", "kanban", "jira", "sprint", "safe", "project management"],
      ["kanban"]           = ["scrum", "agile", "jira", "workflow", "lean"],
      ["jira"]             = ["azure devops", "trello", "linear", "project management", "agile"],
      ["confluence"]       = ["notion", "sharepoint", "documentation", "wiki", "collaboration"],
      ["git"]              = ["github", "gitlab", "bitbucket", "version control", "source control"],
    };

  /// <summary>
  /// Returns true when the resume contains a known transferable equivalent for the job skill.
  /// Out param <paramref name="matchedTerm"/> is the resume phrase that triggered the match.
  /// </summary>
  public static bool IsTransferable(
      string jobSkill,
      string resumeLower,
      out string matchedTerm)
  {
    matchedTerm = string.Empty;

    if (!Equivalences.TryGetValue(jobSkill.Trim(), out var equivalents))
      return false;

    foreach (var equiv in equivalents)
    {
      if (resumeLower.Contains(equiv.ToLowerInvariant()))
      {
        matchedTerm = equiv;
        return true;
      }
    }

    return false;
  }

  /// <summary>
  /// Returns all equivalents for a skill, or empty if not in the map.
  /// </summary>
  public static IReadOnlyList<string> GetEquivalents(string jobSkill) =>
      Equivalences.TryGetValue(jobSkill.Trim(), out var list)
          ? list
          : Array.Empty<string>();
}
