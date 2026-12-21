using JobAutomation.Application.AI.Context;
using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace JobAutomation.AI.Services;

public class SemanticKernelAIService(Kernel kernel, ILogger<SemanticKernelAIService> logger, HookCache hookCache)
    : IAIService
{
  private readonly IChatCompletionService _chat = kernel.GetRequiredService<IChatCompletionService>();
  private readonly HookCache _hookCache = hookCache;
  public async Task<string> GenerateCoverLetterAsync(
      string jobDescription, string resumeText, CancellationToken ct = default)
  {
    try
    {
      logger.LogInformation("Generating cover letter via OpenAI");
      var history = new ChatHistory();
      history.AddSystemMessage(
          "You are a professional career coach. Write concise, compelling cover letters " +
          "tailored to job descriptions. Keep it under 300 words. Professional tone.");
      history.AddUserMessage(
          $"Job Description:\n{jobDescription}\n\nMy Resume:\n{resumeText}\n\n" +
          "Write a tailored cover letter for this position.");

      var settings = new OpenAIPromptExecutionSettings
      {
        Temperature = 0.25,
        TopP = 0.9,
        MaxTokens = 1600
      };
      var result = await _chat.GetChatMessageContentAsync(history, settings, cancellationToken: ct);
      return result.Content ?? string.Empty;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "AI cover letter generation unavailable: {Message}", ex.Message);
      return string.Empty;
    }
  }

  public async Task<int> ComputeMatchScoreAsync(
      string jobDescription, string resumeText, CancellationToken ct = default)
  {
    try
    {
      logger.LogInformation("Computing job match score via OpenAI");
      var history = new ChatHistory();
      history.AddSystemMessage(
          "You are a job matching assistant. Respond ONLY with a number from 0 to 100 " +
          "representing how well the resume matches the job description. No explanation.");
      history.AddUserMessage(
          $"Job Description:\n{jobDescription}\n\nResume:\n{resumeText}\n\nMatch score (0-100):");
      var result = await _chat.GetChatMessageContentAsync(history, cancellationToken: ct);
      return int.TryParse(result.Content?.Trim(), out var score)
          ? Math.Clamp(score, 0, 100)
          : 0;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "AI match score unavailable: {Message}", ex.Message);
      return 0;
    }
  }

  public async Task<string> TailorResumeAsync(
      string jobDescription, string resumeText, CancellationToken ct = default)
  {
    try
    {
      logger.LogInformation("Tailoring resume via OpenAI");
      var history = new ChatHistory();
      history.AddSystemMessage(
          "You are a professional resume writer. Suggest specific improvements to tailor " +
          "the resume for the given job. Return bullet-point suggestions only.");
      history.AddUserMessage(
          $"Job Description:\n{jobDescription}\n\nCurrent Resume:\n{resumeText}\n\n" +
          "Suggest resume improvements for this job:");
      var result = await _chat.GetChatMessageContentAsync(history, cancellationToken: ct);
      return result.Content ?? string.Empty;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "AI resume tailoring unavailable: {Message}", ex.Message);
      return string.Empty;
    }
  }

  public async Task<string> OptimizeResumeAsync(
      string systemPrompt, string userPrompt, CancellationToken ct = default)
  {
    try
    {
      logger.LogInformation("Running ATS resume optimization via OpenAI");

      var history = new ChatHistory();

      //  history.AddSystemMessage(systemPrompt);

      var hooksJson = _hookCache.GetHooks();

                var finalSystemPrompt =
                $"""
          {systemPrompt}

          GLOBAL OPTIMIZATION RULES:

          {hooksJson}

          Use these rules when interpreting skills, grouping technologies,
          and preserving transferable experience.
          """;

      history.AddSystemMessage(finalSystemPrompt);


      history.AddUserMessage(userPrompt);

      var settings =
          new OpenAIPromptExecutionSettings
          {
            Temperature = 0.25,
            TopP        = 0.9,
            MaxTokens   = 12000  // gpt-4o-mini supports 16k output; long resumes need 8k-12k tokens
          };

      var result =
          await _chat.GetChatMessageContentAsync(
              history,
              settings,
              cancellationToken: ct);

      return result.Content ?? "";
    }
    catch (HttpOperationException ex) when
        (ex.StatusCode is System.Net.HttpStatusCode.Unauthorized
                       or System.Net.HttpStatusCode.Forbidden)
    {
      // 401 / 403 are permanent — wrong key, missing scope, or no model access.
      // Re-throw so the caller (trainer loop) can stop immediately instead of
      // burning all retry attempts on a failure that will never recover.
      logger.LogError(ex,
          "AI call permanently blocked ({Status}): {Message}",
          (int?)ex.StatusCode, ex.Message);
      throw;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex,
          "AI resume optimization unavailable: {Message}",
          ex.Message);

      return "";
    }
  }

  public async Task<JobAnalysis> AnalyzeJobAsync(string jobText, CancellationToken ct = default)
  {
    var empty = new JobAnalysis([], [], [], string.Empty, string.Empty);
    if (string.IsNullOrWhiteSpace(jobText)) return empty;

    try
    {
      logger.LogInformation("Analyzing job post structure via OpenAI");
      var history = new ChatHistory();
      history.AddSystemMessage(
          "You are a job analyst. Extract structured information from job postings. " +
          "Respond ONLY with valid JSON matching this schema exactly — no markdown, no explanation:\n" +
          "{\n" +
          "  \"techSkills\": [\"skill1\", \"skill2\"],\n" +
          "  \"softSkills\": [\"skill1\", \"skill2\"],\n" +
          "  \"keyResponsibilities\": [\"responsibility1\", \"responsibility2\"],\n" +
          "  \"yearsRequired\": \"5+\",\n" +
          "  \"seniorityLevel\": \"Senior\"\n" +
          "}");
      history.AddUserMessage(
          $"Extract skills and responsibilities from this job posting:\n\n{jobText}");

      var result = await _chat.GetChatMessageContentAsync(history, cancellationToken: ct);
      var content = result.Content ?? string.Empty;

      // Strip markdown code fences if present
      content = Regex.Replace(content, @"```(?:json)?\s*|\s*```", string.Empty).Trim();

      var doc = JsonSerializer.Deserialize<JsonElement>(content);
      return new JobAnalysis(
          TechSkills:          ReadStringList(doc, "techSkills"),
          SoftSkills:          ReadStringList(doc, "softSkills"),
          KeyResponsibilities: ReadStringList(doc, "keyResponsibilities"),
          YearsRequired:       ReadString(doc, "yearsRequired"),
          SeniorityLevel:      ReadString(doc, "seniorityLevel"));
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "AI job analysis unavailable: {Message}", ex.Message);
      return empty;
    }
  }

  public async Task<JobExtractionResult> ExtractJobAsync(string jobText, CancellationToken ct = default)
  {
    if (string.IsNullOrWhiteSpace(jobText)) return JobExtractionResult.Empty;

    try
    {
      logger.LogInformation("Extracting structured job requirements via OpenAI");
      var history = new ChatHistory();
      history.AddSystemMessage(
          "You are an expert technical recruiter and ATS resume optimizer. " +
          "Return valid JSON only — no markdown, no explanation. " +
          "Schema: { \"technicalSkills\": [], \"tools\": [], \"softSkills\": [], " +
          "\"responsibilities\": [], \"classifiedSkills\": [{\"skill\":\"\",\"category\":\"\"}], " +
          "\"domainKeywords\": [], \"senioritySignals\": [], \"requiredRoles\": [] }");
      history.AddUserMessage(
          "Extract structured metadata from the job description.\n\n" +
          "Return JSON only.\n\n" +
          "FIELDS:\n" +
          "TechnicalSkills — languages, frameworks, platforms\n" +
          "Tools — DevOps, cloud, IDEs, tooling\n" +
          "SoftSkills — interpersonal/behavioural\n" +
          "Responsibilities — 3-10 concise action phrases\n" +
          "ClassifiedSkills — each skill with category: Language|Framework|Database|Cloud|DevOps|AI|DataEngineering|Security|Testing|Architecture|Messaging|Tool|Other\n" +
          "DomainKeywords — industry/domain (finance, healthcare, SaaS…)\n" +
          "SenioritySignals — level/experience signals (senior, 5+ years…)\n" +
          "RequiredRoles — exact job titles or role names being hired for (e.g. 'Senior Java Backend Engineer', 'Lead Developer'); include all variants mentioned\n\n" +
          $"JOB DESCRIPTION:\n<<<\n{jobText}\n>>>");

      var result = await _chat.GetChatMessageContentAsync(history, cancellationToken: ct);
      var content = result.Content ?? string.Empty;

      content = Regex.Replace(content, @"```(?:json)?\s*|\s*```", string.Empty).Trim();

      var doc = JsonSerializer.Deserialize<JsonElement>(content);
      return new JobExtractionResult(
          TechnicalSkills:  ReadStringList(doc, "technicalSkills"),
          Tools:            ReadStringList(doc, "tools"),
          SoftSkills:       ReadStringList(doc, "softSkills"),
          Responsibilities: ReadStringList(doc, "responsibilities"),
          DomainKeywords:   ReadStringList(doc, "domainKeywords"),
          SenioritySignals: ReadStringList(doc, "senioritySignals"),
          ClassifiedSkills: [],
          RequiredRoles:    ReadStringList(doc, "requiredRoles"));
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "AI job extraction unavailable: {Message}", ex.Message);
      return JobExtractionResult.Empty;
    }
  }

  public async Task<List<ClassifiedSkill>> ClassifySkillsAsync(
      List<string> skills, CancellationToken ct = default)
  {
    if (skills is not { Count: > 0 }) return [];

    try
    {
      logger.LogInformation("Classifying {Count} skills via OpenAI", skills.Count);

      var history = new ChatHistory();
      history.AddSystemMessage(
          "You are a senior technical recruiter and software architect.\n\n" +
          "Your task is to classify job skills into structured categories for resume optimization.\n\n" +
          "Use these categories:\n" +
          "Language, Framework, Database, Cloud, DevOps, AI, DataEngineering, Security, Tool, Testing, Architecture, Messaging, OperatingSystem, SoftSkill, Other\n\n" +
          "Classification guidelines:\n" +
          "Language        — programming languages (Java, C#, Python, Go, JavaScript, TypeScript, Kotlin, Scala, Rust, Swift)\n" +
          "Framework       — application frameworks and libraries (Spring Boot, ASP.NET Core, React, Angular, Vue, Next.js, Django, Flask, FastAPI, Node.js, NestJS, Blazor)\n" +
          "Database        — data storage (PostgreSQL, MySQL, SQL Server, MongoDB, Oracle, Redis, Cassandra, DynamoDB, Elasticsearch, Snowflake, BigQuery)\n" +
          "Cloud           — cloud platforms and managed services (AWS, Azure, GCP, Firebase, EC2, S3, Lambda, EKS, Azure Functions, Cosmos DB)\n" +
          "DevOps          — deployment, infrastructure, observability (Docker, Kubernetes, Terraform, Helm, Ansible, Jenkins, CI/CD, ArgoCD, Prometheus, Grafana, Datadog)\n" +
          "AI              — machine learning and generative AI (LLM, OpenAI, TensorFlow, PyTorch, Scikit-learn, Hugging Face, NLP, RAG, LangChain, Semantic Kernel)\n" +
          "DataEngineering — data pipelines and analytics engineering (Apache Spark, Airflow, dbt, Databricks, Kafka, Flink, ETL, SSIS, Power BI, Tableau, Pandas, PySpark, Delta Lake, Data Warehouse)\n" +
          "Security        — auth, identity, and application security (OAuth2, JWT, OpenID Connect, Keycloak, SSO, SAML, LDAP, OWASP, DevSecOps, SSL/TLS)\n" +
          "Tool            — developer tools and IDEs (Git, Jira, Postman, Swagger, Figma, Confluence, VS Code, IntelliJ)\n" +
          "Testing         — testing frameworks and methodologies (JUnit, NUnit, PyTest, Selenium, Playwright, Cypress, Jest, TDD, BDD)\n" +
          "Architecture    — system design patterns (Microservices, Clean Architecture, CQRS, DDD, Event Sourcing, REST API, gRPC, GraphQL, Serverless)\n" +
          "Messaging       — message brokers and event streaming (Kafka, RabbitMQ, Azure Service Bus, AWS SQS, NATS, ActiveMQ)\n" +
          "OperatingSystem — operating systems (Linux, Unix, Linux/Unix, Windows, Windows Server, macOS, Ubuntu, Debian, CentOS, RHEL, Alpine, Android, iOS)\n" +
          "SoftSkill       — interpersonal and professional skills (communication, interpersonal skills, time management, teamwork, leadership, problem solving, adaptability, presentation, negotiation, mentoring, emotional intelligence)\n" +
          "Other           — anything that does not fit the above\n\n" +
          "Return valid JSON only. No explanation. No markdown.\n" +
          "Schema: [{\"skill\":\"C#\",\"category\":\"Language\"}, ...]");

      history.AddUserMessage(
          $"Classify these skills:\n{string.Join(", ", skills)}");

      var result  = await _chat.GetChatMessageContentAsync(history, cancellationToken: ct);
      var content = result.Content ?? string.Empty;
      content = Regex.Replace(content, @"```(?:json)?\s*|\s*```", string.Empty).Trim();

      var items = JsonSerializer.Deserialize<JsonElement>(content);
      if (items.ValueKind != JsonValueKind.Array) return FallbackClassify(skills);

      return items.EnumerateArray()
          .Select(el =>
          {
            var skill    = el.TryGetProperty("skill",    out var s) ? s.GetString() ?? "" : "";
            var catStr   = el.TryGetProperty("category", out var c) ? c.GetString() ?? "" : "";
            var category = Enum.TryParse<SkillCategory>(catStr, ignoreCase: true, out var parsed)
                ? parsed
                : SkillCategory.Other;
            return new ClassifiedSkill(skill, category);
          })
          .Where(cs => !string.IsNullOrWhiteSpace(cs.Skill))
          .ToList();
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "AI skill classification unavailable: {Message}", ex.Message);
      return FallbackClassify(skills);
    }
  }

  public async Task<string> GenerateSkillLearningRoadmapAsync(
      List<string> gapSkills,
      List<string> partialSkills,
      string jobTitle,
      CancellationToken ct = default)
  {
    if (gapSkills.Count == 0 && partialSkills.Count == 0)
      return string.Empty;

    try
    {
      logger.LogInformation(
          "Generating skill learning roadmap for {GapCount} gaps, {PartialCount} partials",
          gapSkills.Count, partialSkills.Count);

      var history = new ChatHistory();
      history.AddSystemMessage(
          "You are a senior software engineering mentor who creates practical, opinionated " +
          "learning roadmaps for developers trying to land specific roles.\n\n" +
          "Rules:\n" +
          "1. Prioritise skills by ROI — what gets the candidate past the ATS screen and " +
             "impresses in interviews fastest.\n" +
          "2. For each skill, give:\n" +
          "   • Why it matters for this role (1 line)\n" +
          "   • The single best free resource (official docs, freeCodeCamp, YouTube channel name)\n" +
          "   • Realistic effort to be interview-ready: e.g. '2–3 evenings'\n" +
          "3. Partial skills first (candidate already has a base — quick wins).\n" +
          "4. Gap skills after — ordered from most impactful to least.\n" +
          "5. Close with a 'Quick Project Idea' — one mini-project that lets the candidate " +
             "demonstrate 3+ of these skills together.\n" +
          "6. Format as clean Markdown. No waffle. Be direct.");

      var gapLine     = gapSkills.Count > 0
          ? $"Missing entirely: {string.Join(", ", gapSkills)}"
          : string.Empty;
      var partialLine = partialSkills.Count > 0
          ? $"Partially covered (related experience exists): {string.Join(", ", partialSkills)}"
          : string.Empty;

      history.AddUserMessage(
          $"Target role: {jobTitle}\n" +
          (partialLine.Length > 0 ? partialLine + "\n" : "") +
          (gapLine.Length > 0 ? gapLine + "\n" : "") +
          "\nCreate a focused learning roadmap for this developer:");

      var settings = new OpenAIPromptExecutionSettings
      {
        Temperature = 0.3,
        TopP        = 0.9,
        MaxTokens   = 1800
      };

      var result = await _chat.GetChatMessageContentAsync(history, settings, cancellationToken: ct);
      return result.Content ?? string.Empty;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Skill learning roadmap generation unavailable: {Message}", ex.Message);
      return string.Empty;
    }
  }

  public async Task<string> GenerateBackendBulletsAsync(
      string projectDescription,
      List<string> requiredSkills,
      string jobTitle,
      CancellationToken ct = default)
  {
    if (string.IsNullOrWhiteSpace(projectDescription) || requiredSkills.Count == 0)
      return string.Empty;

    try
    {
      logger.LogInformation(
          "Generating backend role bullets for {SkillCount} required skills",
          requiredSkills.Count);

      var history = new ChatHistory();
      history.AddSystemMessage(
          "You are an expert resume writer specialising in backend engineering roles.\n\n" +
          "Task: generate 4–6 strong, ATS-optimised responsibility bullets for a backend developer's " +
          "project entry. Each bullet must:\n" +
          "  • Start with a strong past-tense action verb (Designed, Implemented, Optimised, etc.)\n" +
          "  • Name at least one required skill explicitly by its exact job-posting term\n" +
          "  • Include a quantifier where plausible (e.g. 'reduced latency by ~30%%', " +
             "'served 10k+ requests/day', 'cut build time from 8 min to 3 min')\n" +
          "  • Be ≤ 20 words\n" +
          "  • Distribute required skills across bullets — no skill repeated in consecutive lines\n\n" +
          "Format: one bullet per line, no numbering, no preamble. Return bullets only.");

      history.AddUserMessage(
          $"Target role: {jobTitle}\n" +
          $"Required skills to mention: {string.Join(", ", requiredSkills)}\n\n" +
          $"Project context:\n{projectDescription}\n\n" +
          "Generate the responsibility bullets:");

      var settings = new OpenAIPromptExecutionSettings
      {
        Temperature = 0.35,
        TopP        = 0.9,
        MaxTokens   = 600
      };

      var result = await _chat.GetChatMessageContentAsync(history, settings, cancellationToken: ct);
      return result.Content ?? string.Empty;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Backend bullet generation unavailable: {Message}", ex.Message);
      return string.Empty;
    }
  }

  public async Task<float[]?> GenerateEmbeddingAsync(string text, CancellationToken ct = default)
  {
    try
    {
      var generator = kernel.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();
      var results   = await generator.GenerateAsync([text], cancellationToken: ct);
      return results[0].Vector.ToArray();
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Embedding generation unavailable: {Message}", ex.Message);
      return null;
    }
  }

  public async Task<Dictionary<string, float[]>> GenerateEmbeddingsBatchAsync(
      IEnumerable<string> texts, CancellationToken ct = default)
  {
    try
    {
      var textList  = texts.ToList();
      logger.LogInformation("Generating embeddings batch for {Count} texts", textList.Count);

      var generator = kernel.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();
      var result    = new Dictionary<string, float[]>(StringComparer.OrdinalIgnoreCase);

      // Batch in groups of 20 to stay within API rate limits
      foreach (var chunk in textList.Chunk(20))
      {
        var embeddings = await generator.GenerateAsync(chunk, cancellationToken: ct);
        for (var i = 0; i < chunk.Length; i++)
          result[chunk[i]] = embeddings[i].Vector.ToArray();
      }

      return result;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Embedding batch generation unavailable: {Message}", ex.Message);
      return [];
    }
  }

  // Deterministic fallback — delegates to shared SkillCategoryGuesser (no AI call)
  private static List<ClassifiedSkill> FallbackClassify(List<string> skills) =>
      skills.Select(s => new ClassifiedSkill(s, SkillCategoryGuesser.Guess(s))).ToList();

  private static List<string> ReadStringList(JsonElement doc, string key)
  {
    if (doc.TryGetProperty(key, out var el) && el.ValueKind == JsonValueKind.Array)
      return el.EnumerateArray()
               .Select(x => x.GetString() ?? string.Empty)
               .Where(s => !string.IsNullOrWhiteSpace(s))
               .ToList();
    return [];
  }

  private static string ReadString(JsonElement doc, string key) =>
      doc.TryGetProperty(key, out var el) ? el.GetString() ?? string.Empty : string.Empty;
}
