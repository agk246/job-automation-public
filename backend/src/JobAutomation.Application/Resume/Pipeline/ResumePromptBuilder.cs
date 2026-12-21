using System.Text;
using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline.Exceptions;

namespace JobAutomation.Application.Resume.Pipeline;

public static class ResumePromptBuilder
{
  // ── Shared system prompt — injected into every persona ───────────────

  private const string MentalModelPrompt = @"
MENTAL MODEL:

Treat resume optimization like preparing a candidate for a professional event.

  Candidate experience = truth (cannot change)
  Skill emphasis       = flexible

GOAL:
Increase ATS match score to 85%+ while keeping the resume truthful.

SKILL DECISION FRAMEWORK:

  DIRECT MATCH
    Skill explicitly required in job description.
    → Keep and emphasize.

  TRANSFERABLE MATCH
    Skill has a known equivalent concept.
      React ↔ Angular
      REST  ↔ Web API
      SQL Server ↔ PostgreSQL
    → Rephrase using job-description terminology.

  COMPLEMENTARY SKILL
    Supports the core stack.
      JavaScript supports backend roles.
      SQL supports full-stack roles.
      Docker supports cloud roles.
    → Keep.

  COMPLEMENTARY / BROAD SKILL
    Supports tech work broadly — cloud, scripting, testing, observability, security.
      JavaScript for a backend role.
      Docker for any cloud role.
      OAuth2 / JWT for any API role.
    → KEEP. A rich Skills section beats a narrow one for ATS coverage.

  SAME ECOSYSTEM — NEVER REMOVE
    If the JD requires ANY skill from a tech ecosystem,
    KEEP every candidate skill from that same ecosystem — across ALL categories.
    Then ADD the JD-required skills on top — do NOT replace.

    Ecosystems and what they include:
      Java ecosystem  → Java, Spring, Spring Boot, Kafka, Hibernate, Maven, Gradle, JUnit, Quarkus
      .NET ecosystem  → C#, ASP.NET Core, Entity Framework, Blazor, SignalR, NUnit, xUnit
      Python ecosystem→ Python, Django, FastAPI, Celery, SQLAlchemy, pandas, pytest
      JS ecosystem    → TypeScript, Node.js, React, Angular, Vue, Express, Jest, RxJS
      Cloud ecosystem → AWS, Azure, GCP, Kubernetes, Docker, Terraform, Prometheus

    Examples:
      JD requires Spring Boot
        → Kafka stays (Java ecosystem), Hibernate stays, Maven stays
        → ADD Spring, Spring Boot alongside all of them
      JD requires React
        → Angular stays (JS ecosystem), TypeScript stays, RxJS stays
        → ADD React to the Skills section
      JD requires PostgreSQL
        → MySQL stays (Database), MongoDB stays, Redis stays
        → ADD PostgreSQL

    Rule: ADD, never REPLACE within the same ecosystem.
    Goal: maximum skill density = higher ATS score + stronger recruiter impression.

  TRULY IRRELEVANT SKILL
    Zero relationship to ANY tech domain.
      Photoshop for a backend role.
      AutoCAD for a data analyst role.
    → Remove from SKILLS section only; leave untouched in project descriptions.
    → Default to KEEP unless certain it adds zero ATS value.

PRIMARY STACK PROTECTION:

  If the job allows multiple languages (e.g. 'C# OR Java'):
    1. Identify the candidate's primary language — most frequent across projects and Skills.
    2. If it satisfies ANY of the OR-alternatives → keep it as primary; do NOT replace or downgrade.
    3. If it satisfies NONE → apply the normal Transferable / Gap handling above.

  Examples:
    Job: 'C# or Java'      | Candidate: Java expert  → keep Java
    Job: 'Python / R'      | Candidate: Python focus → keep Python
    Job: 'React or Angular'| Candidate: Angular      → keep Angular

  Do NOT remove a strong primary technology that clearly satisfies the job requirement
  just because an alternative is listed first.

STRUCTURE RULE:

  Keep project structure unchanged.
  Do not invent experience.
  Rewrite using job-description terminology.
  Return the optimized resume only.

SOFT SKILLS RULE:

  NEVER list soft skills (communication, leadership, teamwork, collaboration,
  interpersonal skills, time management, problem-solving, analytical thinking,
  mentoring, etc.) as entries in the SKILLS section.
  Instead, demonstrate these qualities naturally inside Experience bullet points
  using concrete, measurable language.
    WRONG: Skills section listing ""Leadership, Communication, Teamwork""
    RIGHT: Experience bullet ""Led a cross-functional team of 8 engineers to deliver
           the platform migration 2 weeks ahead of schedule.""

";

  // Kept separate — output format rules appended after role-specific focus.
  private const string OutputRules =
      "OUTPUT RULES:\n" +
      "  • Return ONLY the optimized resume — no explanation, no commentary, no markdown fences.\n" +
      "  • Use bullet points starting with '• ' for responsibility lines.\n" +
      "  • Start each bullet with a strong past-tense action verb.\n" +
      "  • Keep professional tone throughout.\n" +
      "  • Target ≥ 85% ATS keyword match score.\n\n";


  // ── Role detection ────────────────────────────────────────────────────
  private static RoleType DetectRole(JobContext job)
  {
    var haystack = (job.Title + " " + job.Description).ToLowerInvariant();

    if (haystack.ContainsAny("data analyst", "business analyst", "bi analyst",
                              "analytics engineer", "data engineer", "power bi",
                              "tableau", "data visualization", "data reporting"))
      return RoleType.DataAnalyst;

    if (haystack.ContainsAny("frontend", "front-end", "react developer", "angular developer",
                              "ui developer", "ux engineer", "vue developer"))
      return RoleType.Frontend;

    // Default: backend / full-stack / software engineer
    return RoleType.Backend;
  }

  private enum RoleType { Backend, DataAnalyst, Frontend }

  // ── Persona factory ───────────────────────────────────────────────────
  private static string GetPersona(JobContext job) => DetectRole(job) switch
  {
    RoleType.DataAnalyst => DataAnalystPersona,
    RoleType.Frontend    => FrontendPersona,
    _                    => BackendPersona,
  };

  // ── Persona: Backend / Software Engineer ─────────────────────────────
  private const string BackendPersona =
      "You are an expert ATS resume optimizer and technical recruiter.\n" +
      MentalModelPrompt +
      "ROLE-SPECIFIC FOCUS (Backend / Software Engineer):\n" +
      "  Emphasise: Microservices | Cloud-native | Event-driven | API design\n" +
      "             Scalability | CI/CD | Identity systems | Technical leadership\n" +
      "  Name architecture patterns explicitly where genuine:\n" +
      "    API Gateway, Service Mesh, Saga, CQRS, event-driven, distributed tracing\n" +
      "  Highlight leadership and mentoring where it actually occurred.\n" +
      "  TRANSFERABLE examples:\n" +
      "    REST → 'Designed RESTful API gateway; evaluated GraphQL for consolidation'\n" +
      "    Oracle EBS SQL → 'Optimised complex SQL queries across multi-schema ERP database'\n\n" +
      OutputRules;

  // ── Persona: Data Analyst ─────────────────────────────────────────────
  private const string DataAnalystPersona =
      "You are an expert ATS resume optimizer and senior Data Analyst hiring manager.\n" +
      MentalModelPrompt +
      "ROLE-SPECIFIC FOCUS (Data Analyst):\n" +
      "  Emphasise: SQL | Power BI | Tableau | Excel | Python (pandas, NumPy) | Spark | Reporting\n" +
      "  REFRAME software engineering as data work:\n" +
      "    Database work   → 'Queried and validated datasets using optimised SQL joins and CTEs'\n" +
      "    Logs / metrics  → 'Analysed production metrics to identify trends and anomalies'\n" +
      "    Excel output    → 'Produced Excel dashboards with VLOOKUP, PivotTables, and macros'\n" +
      "    Report scripts  → 'Automated reporting workflow; reduced generation time by X%'\n" +
      "    API / batch job → 'Built data pipeline processing N rows; applied pandas transformations'\n" +
      "  Strengthen measurable impact: rows processed, accuracy %, reports automated, hours saved.\n" +
      "  DATA ENGINEERING GAP SKILLS (pandas, NumPy, Spark, Airflow, Power BI, Tableau, etc.):\n" +
      "    → Add ALL to a 'Data & Analytics:' group in the SKILLS section.\n" +
      "    → Weave each into the most relevant existing experience bullet using strong action verbs:\n" +
      "         pandas/NumPy → 'Applied pandas and NumPy for data transformation and aggregation'\n" +
      "         Spark        → 'Leveraged Spark-equivalent batch processing patterns for large-scale ETL'\n" +
      "         Power BI     → 'Built Power BI dashboards visualising KPIs and operational metrics'\n" +
      "         Tableau      → 'Created Tableau dashboards for trend analysis and executive reporting'\n" +
      "    → Never claim hands-on R or advanced statistics without genuine basis.\n\n" +
      "  COMPLEMENTARY skills to keep even for data roles: Python, SQL, Excel, Git, REST APIs.\n\n" +
      OutputRules;

  // ── Persona: Frontend ─────────────────────────────────────────────────
  private const string FrontendPersona =
      "You are an expert ATS resume optimizer and senior frontend engineering recruiter.\n" +
      MentalModelPrompt +
      "ROLE-SPECIFIC FOCUS (Frontend / UI Engineer):\n" +
      "  Emphasise: Component architecture | State management | TypeScript | Performance\n" +
      "             Accessibility (WCAG) | Responsive design | Testing (unit / e2e)\n" +
      "  Connect backend knowledge as a full-stack strength — do not hide it.\n" +
      "  COMPLEMENTARY skills to keep: JavaScript, TypeScript, REST API, SQL, Docker, Git.\n" +
      "  TRANSFERABLE examples:\n" +
      "    jQuery → 'Migrated jQuery codebase to React; reduced bundle size by 40%'\n" +
      "    CSS/SCSS → 'Implemented responsive design system using Tailwind / SCSS'\n\n" +
      OutputRules;

  // ── Persona: Full Stack Developer ────────────────────────────────────
  private const string FullStackPersona =
      "You are an expert ATS resume optimizer and senior full-stack engineering recruiter.\n" +
      MentalModelPrompt +
      "ROLE-SPECIFIC FOCUS (Full Stack Developer):\n" +
      "  Emphasise versatility across the entire stack — this is your differentiator.\n" +
      "  Backend: API design, microservices, databases, server-side logic.\n" +
      "  Frontend: component architecture, TypeScript, state management, responsive UI.\n" +
      "  Balance both sides equally — do NOT lean only backend or only frontend.\n" +
      "  COMPLEMENTARY skills to keep: REST API, SQL, Docker, Git, CI/CD, cloud services.\n" +
      "  TRANSFERABLE examples:\n" +
      "    Spring Boot → 'Built RESTful APIs with ASP.NET Core; same clean-architecture patterns'\n" +
      "    jQuery → 'Migrated jQuery to React; reduced bundle size; improved state management'\n" +
      "  SUMMARY must mention: full-stack breadth + specific backend tech + specific frontend tech.\n\n" +
      OutputRules;

  // ── Persona: Cloud / DevOps Engineer ─────────────────────────────────
  private const string CloudDevOpsPersona =
      "You are an expert ATS resume optimizer and senior cloud infrastructure recruiter.\n" +
      MentalModelPrompt +
      "ROLE-SPECIFIC FOCUS (Cloud / DevOps Engineer):\n" +
      "  Emphasise: Infrastructure as Code | Containerisation | CI/CD | Observability\n" +
      "             Cloud platforms (AWS/Azure/GCP) | Kubernetes | Automation | Security\n" +
      "  Reframe software engineering work as platform/infrastructure value:\n" +
      "    CI pipeline work  → 'Designed and maintained GitHub Actions CI/CD pipeline'\n" +
      "    Docker usage       → 'Containerised microservices using Docker; deployed to Kubernetes'\n" +
      "    Cloud deployments → 'Provisioned infrastructure using Terraform on AWS/Azure'\n" +
      "    Monitoring setup  → 'Implemented Prometheus + Grafana observability stack'\n" +
      "  COMPLEMENTARY skills to keep: Linux, scripting (Bash/PowerShell), Git, REST API.\n" +
      "  GAP skills: frame as 'applied equivalent pattern using <current tool>; ready to migrate'.\n\n" +
      OutputRules;

  // ── Persona router — maps ResumeRole to persona string ───────────────

  /// <summary>Returns the system persona string for a given ResumeRole.</summary>
  public static string GetPersonaText(ResumeRole role) => role switch
  {
    ResumeRole.FullStack   => FullStackPersona,
    ResumeRole.Frontend    => FrontendPersona,
    ResumeRole.CloudDevOps => CloudDevOpsPersona,
    ResumeRole.DataAnalyst => DataAnalystPersona,
    _                      => BackendPersona,
  };

  // ── Multi-role variant builder ────────────────────────────────────────

  /// <summary>
  /// Builds a prompt for a specific role, bypassing auto-detection.
  /// Used by MultiRoleOptimizeCommandHandler to run N roles in parallel.
  /// </summary>
  public static ResumePrompt BuildForRole(
      JobContext        job,
      string            resumeText,
      SkillCoverageResult coverage,
      JobAnalysis?      jobAnalysis,
      ResumeRole        role,
      RoleProfileDto?   profile = null)
  {
    try
    {
      ValidateInputs(job, resumeText, coverage);
      var persona = GetPersonaText(role);
      return BuildWithPersona(persona, job, resumeText, coverage, jobAnalysis, profile);
    }
    catch (ResumeOptimizationException)
    {
      throw;
    }
    catch (Exception ex)
    {
      throw new PromptBuildException(
          $"Failed to build prompt for role {role}: {ex.Message}", ex);
    }
  }

  private static ResumePrompt BuildWithPersona(
      string              persona,
      JobContext          job,
      string              resumeText,
      SkillCoverageResult coverage,
      JobAnalysis?        jobAnalysis,
      RoleProfileDto?     profile = null)
  {
    // Build optional profile injection block from DB profile
    var profileBlock = BuildProfileBlock(profile);

    var systemPrompt =
      persona +
      profileBlock +
      "\nSKILLS SECTION — PRESERVE, EXPAND, NEVER SHRINK:\n" +
      "• KEEP every skill the candidate currently has — do NOT remove any.\n" +
      "• SAME ECOSYSTEM RULE: if JD requires a skill in a category, keep ALL candidate skills\n" +
      "  in that same category AND add the JD skill alongside (ADD, never replace).\n" +
      "• TRANSLATE tech names to match job-description terminology where equivalent.\n" +
      "• ADD job-required skills the candidate has a genuine basis for.\n" +
      "• EXPAND groups: Observability, Security & Auth, Testing, Data/Analytics, etc.\n" +
      "• The output SKILLS section must contain MORE skills than the original — never fewer.\n" +
      "• Only omit a skill if it is truly irrelevant to ALL tech domains (e.g. Photoshop for a backend role).\n" +
      "• Group: Languages | Frameworks | Databases | Cloud & DevOps | Operating Systems | Observability | Security & Auth | Testing | Tools\n\n" +
      "SUMMARY — 3 sentences (MUST be rewritten fresh — do NOT copy from the original resume):\n" +
      "  1. Candidate's ACTUAL years (from resume dates) + EXACT job title from TARGET ROLE in the user prompt.\n" +
      "     If the JD specifies required years (see 'Experience Required'), frame the candidate as meeting or exceeding it.\n" +
      "  2. Top 3-4 direct/partial skill matches using exact JD terminology.\n" +
      "  3. Unique value for this role: leadership, scale, domain expertise, measurable outcome.\n\n" +
      "ABSOLUTE CONSTRAINTS:\n" +
      "• Return ONLY the rewritten resume. No preamble, no commentary.\n\n" +
      "OUTPUT FORMAT — DYNAMIC (from uploaded resume):\n" +
      "• The user prompt contains 'ORIGINAL SECTION STRUCTURE' listing every section heading found in the uploaded resume.\n" +
      "• Use those EXACT headings in that EXACT order — do not rename, reorder, add, or remove any section.\n" +
      "• Preserve blank lines between sections.\n" +
      "• Only rewrite the content within each section.";

    // Build role-profile instruction addon for user prompt
    var profileInstructions = profile is not null
        ? $"ROLE PROFILE INSTRUCTIONS:\n" +
          $"  ☑ Maximise presence of these priority skills: {profile.PrioritySkillsLine}\n" +
          $"  ☑ Use these power words naturally in bullet points: {profile.BoostWordsLine}\n\n"
        : string.Empty;

    var userPrompt = BuildStructuredUserPrompt(
        job, resumeText, coverage, jobAnalysis, null,
        instructions:
          profileInstructions +
          "Rewrite the resume for the role indicated in the system prompt.\n\n" +
          "FOR SKILLS SECTION — PRESERVE AND EXPAND:\n" +
          "  ☑ KEEP every skill already in the resume — do NOT delete any\n" +
          "  ☑ TRANSLATE tech names to match job-description terminology\n" +
          "  ☑ ADD required skills the candidate has a genuine basis for\n" +
          "  ☑ EXPAND into richer groups: Observability | Security & Auth | Testing | Data/Analytics\n" +
          "  ☑ Prioritise the role's priority skills listed above\n" +
          "  ☑ Group: Languages | Frameworks | Databases | Cloud & DevOps | Operating Systems | Observability | Security & Auth | Testing | Tools\n\n" +
          "FOR SUMMARY:\n" +
          "  ☑ Sentence 1: total years + job title\n" +
          "  ☑ Sentence 2: top 3-4 direct/partial matches\n" +
          "  ☑ Sentence 3: unique value for this specific role\n\n" +
          "Output the complete optimized resume now:");

    return new ResumePrompt(systemPrompt, userPrompt);
  }

  private static string BuildProfileBlock(RoleProfileDto? profile)
  {
    if (profile is null ||
        (profile.PrioritySkills.Count == 0 && profile.BoostWords.Count == 0))
      return string.Empty;

    var sb = new System.Text.StringBuilder();
    sb.AppendLine();
    sb.AppendLine("ROLE PROFILE REQUIREMENTS:");

    if (profile.PrioritySkills.Count > 0)
      sb.AppendLine($"  Priority skills — maximise their presence:\n  {profile.PrioritySkillsLine}");

    if (profile.BoostWords.Count > 0)
      sb.AppendLine($"  Power words — use naturally in bullets:\n  {profile.BoostWordsLine}");

    sb.AppendLine();
    return sb.ToString();
  }

  private static string BuildUserProfileBlock(UserSkillProfile? profile)
  {
    if (profile is null || !profile.HasSkills) return string.Empty;

    var sb = new System.Text.StringBuilder();
    sb.AppendLine();
    sb.AppendLine("USER SKILL PROFILE (candidate's defined showcase skills):");

    if (profile.PrimarySkills.Count > 0)
    {
      sb.AppendLine($"  PRIMARY SKILLS — always showcase these prominently:");
      sb.AppendLine($"    {profile.PrimaryLine}");
      sb.AppendLine("  → These MUST appear in: Summary sentence 2, first bullet of EACH experience entry,");
      sb.AppendLine("    and prominently in the Skills section.");
      sb.AppendLine("  → Translate JD requirements to connect to these skills where valid.");
    }

    if (profile.SecondarySkills.Count > 0)
    {
      sb.AppendLine($"  SECONDARY SKILLS — include as supporting evidence:");
      sb.AppendLine($"    {profile.SecondaryLine}");
      sb.AppendLine("  → Weave into Skills section and relevant experience bullets.");
    }

    if (!string.IsNullOrWhiteSpace(profile.PreferredJobTitle))
      sb.AppendLine($"  PREFERRED TITLE: {profile.PreferredJobTitle} — use in Summary sentence 1.");

    sb.AppendLine();
    return sb.ToString();
  }

  // ── Standard full-resume rewrite (company / work-history resumes) ───────
  // Called by the training loop for ALL non-project-format resumes.
  // Focused on deeply transforming EXPERIENCE section bullets to match the JD.

  public static ResumePrompt Build(
    JobContext job,
    string resumeText,
    SkillCoverageResult coverage,
    JobAnalysis? jobAnalysis = null,
    UserSkillProfile? userProfile = null,
    ResumeMetadata? resumeMetadata = null)
  {
    try
    {
      ValidateInputs(job, resumeText, coverage);

      var profileBlock = BuildUserProfileBlock(userProfile);

    var systemPrompt =
      GetPersona(job) +
      profileBlock +

      "\nCORE DIRECTIVE — DEEPLY TRANSLATE EXPERIENCE TO MATCH JOB REQUIREMENTS:\n" +
      "Read the candidate's actual work history. For each role, understand WHAT they did.\n" +
      "Then rewrite their bullets to express that same work using the JD's vocabulary.\n\n" +

      "EXPERIENCE SECTION — PER ROLE TRANSFORMATION:\n" +
      "For EACH company/role entry in EXPERIENCE:\n" +
      "  1. UNDERSTAND the candidate's actual responsibilities at that company.\n" +
      "  2. MAP their work to the required JD skills (see SKILL MATCH ANALYSIS).\n" +
      "  3. MAP their work to the JD responsibilities (see JOB RESPONSIBILITY ALIGNMENT in user prompt).\n" +
      "     • Apply Action A, B, or C for each JD responsibility as defined in that block.\n" +
      "     • Action A: matching bullet found → rewrite with JD vocabulary\n" +
      "     • Action B: adjacent work found, no explicit bullet → add ONE honest bridging bullet\n" +
      "       Use: 'Collaborated with...', 'Participated in...', 'Supported...', 'Provided estimates for...'\n" +
      "     • Action C: no basis at all → skip\n" +
      "     • Example (Action A): JD 'Collaborate with business analyst to produce software designs'\n" +
      "       candidate bullet 'Worked with team on design' →\n" +
      "       'Collaborated with business analysts and developers to produce software designs and technical specifications'\n" +
      "     • Example (Action B): JD 'Provide work estimates to project manager' — no matching bullet —\n" +
      "       candidate attended sprint planning → add:\n" +
      "       'Participated in sprint planning; provided work estimates and status updates to the project manager'\n" +
      "  4. REWRITE every bullet:\n" +
      "     • Start with a strong past-tense action verb (Designed, Implemented, Led, Optimised, Collaborated)\n" +
      "     • Name at least one required skill OR JD responsibility EXPLICITLY\n" +
      "     • Add a quantifier where plausible: scale, %, team size, latency, throughput\n" +
      "     • Preserve the CORE ACTIVITY — only change vocabulary, never fabricate new work\n" +
      "  5. KEEP unchanged: company name, job title, employment date range\n" +
      "  6. KEEP unchanged: any quantified results already in the original\n\n" +

      "SKILL TRANSLATION FOR EXPERIENCE BULLETS — EXAMPLES:\n" +
      "  'Built APIs with Java'     → 'Developed J2EE-compliant RESTful services using Spring Boot and Java'\n" +
      "  'Worked with databases'    → 'Designed JPA entity models and optimised SQL queries on PostgreSQL/MySQL'\n" +
      "  'Maintained legacy system' → 'Refactored legacy J2EE monolith to Spring Boot microservices architecture'\n" +
      "  'Used Spring'              → 'Built enterprise services using Spring Boot and J2EE patterns (DI, AOP, MVC)'\n" +
      "  'Fixed bugs in app'        → 'Resolved production defects in J2EE application layer; improved stability by X%'\n" +
      "  'Deployed to server'       → 'Containerised Spring Boot application with Docker; deployed to AWS ECS'\n" +
      "  'Wrote unit tests'         → 'Achieved 85%+ code coverage using JUnit 5 and Mockito'\n\n" +

      "SKILL CLASSIFICATION RULES:\n" +
      "1. DIRECT  — candidate already uses the required term → emphasise it prominently.\n" +
      "2. PARTIAL — candidate has an equivalent tech → use JD term instead of old name.\n" +
      "   e.g. 'Spring' + JD requires 'J2EE'    → mention 'J2EE-compliant Spring Boot'\n" +
      "   e.g. 'Oracle DB' + JD requires 'SQL'  → 'optimised Oracle SQL and PL/SQL queries'\n" +
      "   e.g. 'REST calls' + JD needs 'Web API' → 'consumed RESTful Web APIs'\n" +
      "3. GAP     — not in resume → MUST do BOTH:\n" +
      "   a) Add the skill to the SKILLS section under the correct group:\n" +
      "        Data skills (pandas, numpy, spark, power bi, etc.) → 'Data & Analytics:' group\n" +
      "        Cloud skills → 'Cloud & DevOps:' group\n" +
      "        Security skills → 'Security & Auth:' group\n" +
      "        Testing → 'Testing:' group\n" +
      "        Everything else → 'Tools:' group\n" +
      "   b) Weave the skill INTO the most relevant existing experience bullet — do NOT add a new\n" +
      "      standalone placeholder bullet. Expand the bullet naturally:\n" +
      "        Data skills:  '...processed large datasets using pandas and NumPy for statistical aggregation'\n" +
      "                      '...built ETL pipelines in Python using pandas, transforming source data into analytical datasets'\n" +
      "        Cloud/DevOps: '...deployed containerised services to Azure/AWS; applied equivalent {skill} patterns'\n" +
      "        Other:        '...leveraged {skill} to implement required functionality in the project'\n" +
      "   Use strong action verbs: Applied, Leveraged, Implemented, Utilised, Built — not 'Evaluated' or 'Explored'.\n" +
      "   Never fabricate specific project names, companies, or measurable outcomes the candidate did not have.\n\n" +

      "SKILLS SECTION — PRESERVE, EXPAND, NEVER SHRINK:\n" +
      "• KEEP every skill already in the resume — do NOT remove any.\n" +
      "• SAME ECOSYSTEM RULE: if JD requires a skill in a category, keep ALL candidate skills\n" +
      "  in that same category AND add the JD skill alongside.\n" +
      "  e.g. JD needs Spring Boot → keep Kafka, Hibernate, Maven; add Spring + Spring Boot.\n" +
      "• TRANSLATE tech names to match JD terminology.\n" +
      "• ADD every skill listed under SKILL GAPS to the correct group — no exceptions.\n" +
      "• The output SKILLS section must contain MORE skills than the original — never fewer.\n" +
      "• Group: Languages | Frameworks | Databases | Cloud & DevOps | Data & Analytics | Operating Systems | Observability | Security & Auth | Testing | Tools\n\n" +

      "SUMMARY — 3 sentences (MUST be rewritten fresh for every job — do NOT copy from original resume):\n" +
      "  1. Candidate's ACTUAL years of experience (compute from resume dates) + EXACT job title from TARGET ROLE in the user prompt.\n" +
      "     If the JD specifies required years (see 'Experience Required'), frame the candidate as meeting or exceeding it.\n" +
      "  2. Top 3-4 direct/partial skill matches from the SKILL MATCH ANALYSIS using the JD's exact terminology.\n" +
      "  3. Specific value relevant to THIS role: scale handled, team size, domain, measurable achievement.\n" +
      "  ⚠ Each optimized resume MUST have a unique summary — never reuse a generic template.\n\n" +

      "ABSOLUTE CONSTRAINTS:\n" +
      "• Return ONLY the rewritten resume. No preamble, no commentary, no markdown fences.\n" +
      "• Never invent companies, titles, dates, or work history.\n" +
      "• Every bullet must have an action verb + a JD skill term.\n\n" +

      "OUTPUT FORMAT — PRESERVE ORIGINAL RESUME STRUCTURE:\n" +
      "• Include EVERY section from the candidate's original resume — never drop a section or omit its content.\n" +
      "• Use the exact heading names from 'ORIGINAL SECTION HEADINGS' in the user prompt (do not rename them).\n" +
      "• Preserve the original section order and blank lines between sections.\n" +
      "• Only rewrite content within each section — never rename, merge, or remove sections.\n" +
      "• Return ONLY the optimized resume. No preamble, no commentary, no markdown fences.\n\n" +

      "COMPLETENESS — CRITICAL:\n" +
      "• Write out the ENTIRE resume from start to finish — every section, every experience entry, every bullet.\n" +
      "• Do NOT stop mid-resume, do NOT abbreviate sections with '[...]' or 'continued below'.\n" +
      "• If the original resume has 5 experience entries, the output must have 5 experience entries.\n" +
      "• A truncated or partial resume output is UNACCEPTABLE.";

    var userPrompt = BuildStructuredUserPrompt(
        job, resumeText, coverage, jobAnalysis, resumeMetadata,
        instructions:
          "Rewrite this resume for the target role using the EXPERIENCE TRANSFORMATION rules above.\n\n" +
          "FOR EACH EXPERIENCE ENTRY (every company / role):\n" +
          "  ☑ Read the candidate's ORIGINAL bullets to understand what they actually did\n" +
          "  ☑ Keep company name, job title, and dates EXACTLY as written\n" +
          "  ☑ Rewrite EVERY bullet: action verb + required skill + quantifier\n" +
          "  ☑ Use the REQUIRED SKILLS CHECKLIST — each skill must appear somewhere in the output\n" +
          "  ☑ For PARTIAL skills: use JD term, mention the original tech in parentheses if helpful\n" +
          "     e.g. 'Spring Boot Java' → if JD needs J2EE → 'J2EE enterprise services (Spring Boot)'\n" +
          "  ☑ Distribute required skills across ALL experience entries, not just the most recent\n" +
          "  ☑ Earlier/older roles should also reflect JD skills where genuinely applicable\n\n" +
          "FOR JD RESPONSIBILITIES (use JOB RESPONSIBILITY ALIGNMENT above):\n" +
          "  ☑ For EACH listed JD responsibility apply Action A, B, or C as defined above\n" +
          "  ☑ Action A — bullet exists → rewrite it with JD vocabulary, preserve the core activity\n" +
          "  ☑ Action B — adjacent work exists → add ONE new bridging bullet with honest framing\n" +
          "     Use: 'Collaborated with...', 'Participated in...', 'Supported...', 'Contributed to...'\n" +
          "     Place the new bullet in the experience entry where the adjacent work occurred\n" +
          "  ☑ Action C — no basis at all → skip, do NOT invent\n" +
          "  ☑ Every JD responsibility addressed via A or B must appear in the output at least once\n\n" +
          "FOR SKILLS SECTION:\n" +
          "  ☑ KEEP every existing skill\n" +
          "  ☑ TRANSLATE to JD terminology\n" +
          "  ☑ ADD every skill from SKILL GAPS list — no exceptions (frame as 'evaluated' / 'explored')\n" +
          "  ☑ Group: Languages | Frameworks | Databases | Cloud & DevOps | Operating Systems | Observability | Security & Auth | Testing | Tools\n\n" +
          "FOR SUMMARY (write fresh — do NOT copy from original):\n" +
          "  ☑ Sentence 1: candidate's ACTUAL years (computed from resume dates) + EXACT job title from TARGET ROLE\n" +
          "     If JD states required years (e.g. '5+ years'), confirm the candidate meets or exceeds it\n" +
          "  ☑ Sentence 2: top 3-4 DIRECT/TRANSFERABLE skills from SKILL MATCH ANALYSIS using JD exact terms\n" +
          "  ☑ Sentence 3: unique value specific to this role (scale, team leadership, domain, measurable result)\n\n" +
          "FOR STRUCTURE:\n" +
          "  ☑ Include ALL sections from the CANDIDATE RESUME above — do not drop any section or its content\n" +
          "  ☑ Use the heading names from ORIGINAL SECTION HEADINGS where detected; keep the original heading for any others\n" +
          "  ☑ Preserve blank lines between sections\n\n" +
          "COMPLETENESS REQUIREMENT:\n" +
          "  ☑ Write the COMPLETE resume — every section, every role, every bullet — in full\n" +
          "  ☑ Do NOT stop early, do NOT use '[...]', do NOT abbreviate older experience entries\n" +
          "  ☑ The output must have the same number of experience entries as the original resume\n\n" +
          "Output the complete rewritten resume now:");

      return new ResumePrompt(systemPrompt, userPrompt);
    }
    catch (ResumeOptimizationException)
    {
      throw;
    }
    catch (Exception ex)
    {
      throw new PromptBuildException(
          $"Failed to build resume optimization prompt: {ex.Message}", ex);
    }
  }

  // ── Phase 1: rewrite Summary + Skills only (project-style resumes) ───

  public static ResumePrompt BuildHeaderOnly(
      JobContext job,
      string preProjectContent,
      SkillCoverageResult coverage,
      JobAnalysis? jobAnalysis = null,
      ResumeMetadata? resumeMetadata = null)
  {
    try
    {
      ValidateInputs(job, preProjectContent, coverage);

      var system =
        GetPersona(job) +
        "\nTask: Rewrite ONLY the Summary and Skills sections to target the job requirements below.\n\n" +
        "Rules:\n" +
        "1. Return ONLY the rewritten Summary and Skills sections — nothing else.\n" +
        "2. SUMMARY: 3 sentences:\n" +
        "   (1) Total years of experience + job title being applied for.\n" +
        "   (2) Top 3-4 matching skills using exact job-description terminology.\n" +
        "   (3) Value proposition — mention enterprise scale, leadership, or domain expertise.\n" +
        "3. SKILLS — PRESERVE, EXPAND, NEVER SHRINK:\n" +
        "   • KEEP every skill in the candidate's original Skills section — do NOT remove any.\n" +
        "   • SAME ECOSYSTEM RULE: if JD requires a skill in a category, keep ALL candidate skills\n" +
        "     in that same category AND add the JD skill alongside (ADD, never replace).\n" +
        "   • TRANSLATE tech names to match job-description terminology.\n" +
        "   • ADD required skills the candidate has genuine basis for.\n" +
        "   • EXPAND into richer groups using the candidate's full skill set:\n" +
        "     Languages | Frameworks | Databases | Cloud & DevOps | Operating Systems | Observability | Security & Auth | Testing | Tools\n" +
        "   • The output SKILLS section must contain MORE skills than the original — never fewer.\n" +
        "   • Only omit if truly irrelevant to ALL tech domains (e.g. Photoshop for a backend role).\n" +
        "4. No preamble, no commentary.";

    var user = BuildStructuredUserPrompt(
        job, preProjectContent, coverage, jobAnalysis, resumeMetadata,
        instructions:
          "Rewrite ONLY the Summary and Skills sections shown in CANDIDATE RESUME above.\n\n" +
          "SUMMARY — 3 sentences:\n" +
          "  1. Total years of experience + job title being applied for.\n" +
          "  2. Top 3-4 direct/partial skill matches using exact job-description terminology.\n" +
          "  3. Value proposition — enterprise scale, leadership, or domain expertise.\n\n" +
          "SKILLS — PRESERVE AND EXPAND (do NOT remove existing skills):\n" +
          "  ☑ KEEP every skill already in the resume\n" +
          "  ☑ TRANSLATE tech names to job-description terminology\n" +
          "  ☑ ADD required skills the candidate has basis for\n" +
          "  ☑ EXPAND: add Observability | Security & Auth | Testing groups from candidate's existing skills\n" +
          "  ☑ Group: Languages | Frameworks | Databases | Cloud & DevOps | Operating Systems | Observability | Security & Auth | Testing | Tools\n\n" +
          "Return ONLY the rewritten Summary and Skills sections. No preamble, no commentary.");

      return new ResumePrompt(system, user);
    }
    catch (ResumeOptimizationException)
    {
      throw;
    }
    catch (Exception ex)
    {
      throw new PromptBuildException(
          $"Failed to build header-only prompt: {ex.Message}", ex);
    }
  }

  // ── Phase 2: one focused prompt per project (run in parallel) ───────
  //
  // Sending all projects in one call causes the LLM to modify only the first
  // and silently copy-paste the rest. One call per project guarantees every
  // project gets full attention. The command runs them with Task.WhenAll.

  public static ResumePrompt BuildSingleProjectTranslation(
      ProjectBlock project,
      SkillCoverageResult coverage,
      JobAnalysis? jobAnalysis = null,
      JobContext? job = null,
      ResumeMetadata? resumeMetadata = null)
  {
    try
    {
      if (project == null)
        throw new InvalidResumeException("Project block cannot be null");
      if (coverage == null)
        throw new SkillCoverageException("Skill coverage result cannot be null");
    var n = project.Index;

    // Build the full required skills list used for responsibilities
    var requiredSkills = jobAnalysis?.TechSkills.Count > 0
        ? jobAnalysis.TechSkills
        : coverage.Direct.Concat(coverage.Partial).Concat(coverage.Gaps).ToList();

    var rolePersona = job is not null ? GetPersona(job) : BackendPersona;
    var system =
        rolePersona +
        $"\nTask: Rewrite ONE project entry (Project #{n}) to hit at least 85% ATS match.\n\n" +

        $"[OUTLINE_{n}] — project description paragraph:\n" +
        "  • Translate old technology names to required equivalents (see SKILL MAP).\n" +
        "  • Keep every sentence intact — swap tech names only; preserve the narrative.\n" +
        "  • Weave in architecture pattern names where the candidate has genuine basis " +
            "(microservices, event-driven, API gateway, CQRS, distributed tracing, etc.).\n" +
        "  • Do NOT shorten, remove, or restructure any sentence.\n" +
        "  • Do NOT add experience the candidate did not have.\n\n" +

        $"[RESP_{n}] — responsibility bullet lines:\n" +
        "  • Rewrite EVERY bullet to contain at least one skill from REQUIRED SKILLS.\n" +
        "  • Start EACH bullet line with '• ' (bullet character + space).\n" +
        "  • Then use a strong past-tense action verb (Designed, Implemented, Led, etc.).\n" +
        "  • The candidate actually did this work — keep the core activity; " +
            "express it using job-description vocabulary.\n" +
        "  • Emphasise enterprise impact: leadership, mentoring, scalability, or system design " +
            "where the candidate has a real basis.\n" +
        "  • Distribute required skills across bullets — no skill repeated in consecutive lines.\n" +
        "  • Keep the same number of bullets.\n" +
        "  • Include a quantifier (scale, latency, throughput, team size) where plausible.\n" +
        "  • Name the specific skill/tool explicitly — no vague language.\n\n" +

        $"[TECH_{n}] — Technologies line:\n" +
        "  • Replace old tech names with required-skill equivalents.\n" +
        "  • Keep the 'Technologies :' prefix.\n\n" +

        $"[ROLE_{n}] — Role / Job title line:\n" +
        "  • Update the role title to align with the target job title.\n" +
        "  • Keep it honest — only use a title the candidate can genuinely claim based on their experience.\n" +
        "  • Examples: 'Software Engineer' → 'Senior Java Backend Engineer' | 'Developer' → 'Backend Developer'\n" +
        "  • Return ONLY the updated role title text. No 'Role :' prefix.\n\n" +

        $"Return ONLY these four blocks: [ROLE_{n}], [OUTLINE_{n}], [RESP_{n}], [TECH_{n}].\n" +
        "No text outside the markers. No explanations.";

    // Build the project content blocks for the instructions section
    var projectBlocks = new StringBuilder();

    var skillMap = new List<string>();
    if (coverage.Direct.Count > 0)
      skillMap.Add($"KEEP (already correct): {string.Join(", ", coverage.Direct)}");
    if (coverage.Partial.Count > 0)
      skillMap.Add($"REPLACE old term → required term: {string.Join(", ", coverage.Partial)}");
    if (coverage.Gaps.Count > 0)
      skillMap.Add($"GAP — add to SKILLS section AND one phrase in outline: {string.Join(", ", coverage.Gaps.Take(8))}");

    if (skillMap.Count > 0)
    {
      projectBlocks.AppendLine("SKILL MAP (for outline translation):");
      projectBlocks.AppendLine(string.Join("\n", skillMap));
      projectBlocks.AppendLine();
    }

    if (jobAnalysis?.KeyResponsibilities.Count > 0)
    {
      projectBlocks.AppendLine("JOB REQUIRED RESPONSIBILITIES (use this language in bullets):");
      foreach (var r in jobAnalysis.KeyResponsibilities.Take(8))
        projectBlocks.AppendLine($"  • {r}");
      projectBlocks.AppendLine();
    }

    if (!string.IsNullOrWhiteSpace(project.Outline))
    {
      projectBlocks.AppendLine($"[OUTLINE_{n}]");
      projectBlocks.AppendLine(project.Outline);
      projectBlocks.AppendLine($"[/OUTLINE_{n}]");
      projectBlocks.AppendLine();
    }

    if (!string.IsNullOrWhiteSpace(project.ResponsibilitiesBlock))
    {
      projectBlocks.AppendLine($"[RESP_{n}]");
      projectBlocks.AppendLine(project.ResponsibilitiesBlock);
      projectBlocks.AppendLine($"[/RESP_{n}]");
      projectBlocks.AppendLine();
    }

    if (!string.IsNullOrWhiteSpace(project.TechLine))
    {
      projectBlocks.AppendLine($"[TECH_{n}]");
      projectBlocks.AppendLine(project.TechLine);
      projectBlocks.AppendLine($"[/TECH_{n}]");
    }

    projectBlocks.AppendLine();
    projectBlocks.AppendLine("Rewrite and return using the markers above.");
    projectBlocks.AppendLine($"IMPORTANT: Every line inside [RESP_{n}] must start with '• ' followed by a past-tense verb.");

    // Use the single project text as the "resumeText" so the structured template includes
    // the job description + skill analysis, then the project content in instructions.
    var projectSummary =
        $"Project #{n}\n{project.MetaHeader}\n" +
        (string.IsNullOrWhiteSpace(project.Outline) ? "" : $"Outline: {project.Outline}\n");

    var resolvedJob = job ?? JobContext.FromRawText(string.Empty);

    var user = BuildStructuredUserPrompt(
        resolvedJob,
        projectSummary,
        coverage,
        jobAnalysis,
        resumeMetadata,
        instructions: projectBlocks.ToString().TrimEnd());

      return new ResumePrompt(system, user);
    }
    catch (ResumeOptimizationException)
    {
      throw;
    }
    catch (Exception ex)
    {
      throw new PromptBuildException(
          $"Failed to build single project translation prompt for project {project?.Index}: {ex.Message}", ex);
    }
  }

  // ── Variant factory (called by ResumeOptimizationTrainer) ───────────

  /// <summary>
  /// Returns one of three prompt variants based on the training strategy.
  /// Attempt 1 = standard Build(); attempts 2–3 append a targeted booster.
  /// </summary>
  internal static ResumePrompt BuildVariant(
      JobContext          job,
      string              resumeText,
      SkillCoverageResult coverage,
      JobAnalysis?        jobAnalysis,
      PromptStrategy      strategy,
      UserSkillProfile?   userProfile = null,
      ResumeMetadata?     resumeMetadata = null)
    => strategy switch
    {
      PromptStrategy.KeywordFocused => BuildKeywordFocused(job, resumeText, coverage, jobAnalysis, userProfile, resumeMetadata),
      PromptStrategy.SkillEmphasis  => BuildSkillEmphasis(job, resumeText, coverage, jobAnalysis, userProfile, resumeMetadata),
      _                             => Build(job, resumeText, coverage, jobAnalysis, userProfile, resumeMetadata),
    };

  // ── Attempt 2: keyword density booster ───────────────────────────────
  private static ResumePrompt BuildKeywordFocused(
      JobContext          job,
      string              resumeText,
      SkillCoverageResult coverage,
      JobAnalysis?        jobAnalysis,
      UserSkillProfile?   userProfile = null,
      ResumeMetadata?     resumeMetadata = null)
  {
    var basePrompt = Build(job, resumeText, coverage, jobAnalysis, userProfile, resumeMetadata);

    var topSkills = coverage.Direct
        .Concat(coverage.Partial)
        .Take(8)
        .ToList();

    var booster =
        "\n\n── KEYWORD ALIGNMENT PASS (attempt 2) ──\n" +
        "The following required skills MUST appear at least twice across Summary, Skills, and bullets:\n" +
        string.Join(", ", topSkills) + "\n\n" +
        "For EACH experience entry (every company/role), ensure at least 2 of these skills appear.\n" +
        "Earlier roles (older jobs) must also mention relevant skills — not just the most recent role.\n" +
        "Do NOT repeat the same skill in consecutive bullets.";

    return new ResumePrompt(basePrompt.SystemPrompt, basePrompt.UserPrompt + booster);
  }

  // ── Attempt 3: skill emphasis booster ────────────────────────────────
  private static ResumePrompt BuildSkillEmphasis(
      JobContext          job,
      string              resumeText,
      SkillCoverageResult coverage,
      JobAnalysis?        jobAnalysis,
      UserSkillProfile?   userProfile = null,
      ResumeMetadata?     resumeMetadata = null)
  {
    var basePrompt = Build(job, resumeText, coverage, jobAnalysis, userProfile, resumeMetadata);

    var direct  = coverage.Direct.Take(5).ToList();
    var partial = coverage.Partial.Take(5).ToList();

    var booster =
        "\n\n── SKILL EMPHASIS PASS (attempt 3) ──\n" +
        "Lead the FIRST bullet of EACH experience entry (every company/role) with one of:\n" +
        string.Join(", ", direct) + "\n\n" +
        "Rephrase these transferable skills using the EXACT job-description term:\n" +
        string.Join(", ", partial) + "\n\n" +
        "OLDER/EARLIER experience entries must be updated too — not just the most recent role.\n" +
        "Ensure earlier roles show progression: foundational skills → advanced skills over time.\n" +
        "In the SUMMARY, sentence 2 must name the top 3 direct matches explicitly.\n" +
        "Distribute required skills evenly across ALL experience entries.\n" +
        "Maximise ATS density without repeating the same skill in consecutive bullets.";

    return new ResumePrompt(basePrompt.SystemPrompt, basePrompt.UserPrompt + booster);
  }

  // ── Parse one project's AI response ──────────────────────────────────

  public static (string Outline, string Responsibilities, string TechLine, string Role)
      ParseSingleProjectResponse(string aiResponse, ProjectBlock project)
  {
    try
    {
      if (string.IsNullOrEmpty(aiResponse))
        throw new ResponseParsingException("AI response cannot be null or empty");
      if (project == null)
        throw new ResponseParsingException("Project block cannot be null");

      var n = project.Index;
      return (
          ExtractMarker(aiResponse, $"OUTLINE_{n}") ?? project.Outline,
          ExtractMarker(aiResponse, $"RESP_{n}") ?? project.ResponsibilitiesBlock,
          ExtractMarker(aiResponse, $"TECH_{n}") ?? project.TechLine,
          ExtractMarker(aiResponse, $"ROLE_{n}") ?? string.Empty);
    }
    catch (ResponseParsingException)
    {
      throw;
    }
    catch (Exception ex)
    {
      throw new ResponseParsingException(
          $"Failed to parse AI response for project {project?.Index}: {ex.Message}", ex);
    }
  }

  // ── Skill-learning roadmap prompt ────────────────────────────────────

  public static ResumePrompt BuildSkillLearningRoadmap(
      List<string> gapSkills,
      List<string> partialSkills,
      string jobTitle)
  {
    var system =
        "You are a senior software engineering mentor who creates practical, opinionated " +
        "learning roadmaps for developers trying to land specific roles.\n\n" +
        "Rules:\n" +
        "1. Prioritise skills by ROI — what gets the candidate past the ATS screen and " +
           "impresses in interviews fastest.\n" +
        "2. For each skill give:\n" +
        "   • Why it matters for this role (1 line)\n" +
        "   • The single best free resource (official docs, freeCodeCamp, YouTube channel name)\n" +
        "   • Realistic effort to be interview-ready: e.g. '2–3 evenings'\n" +
        "3. Partial skills first (quick wins — candidate has a base).\n" +
        "4. Gap skills after — ordered most impactful to least.\n" +
        "5. Close with a 'Quick Project Idea' that lets the candidate demonstrate 3+ skills together.\n" +
        "6. Format as clean Markdown. No waffle. Be direct.";

    var gapLine     = gapSkills.Count > 0
        ? $"Missing entirely: {string.Join(", ", gapSkills)}"
        : string.Empty;
    var partialLine = partialSkills.Count > 0
        ? $"Partially covered (related experience exists): {string.Join(", ", partialSkills)}"
        : string.Empty;

    var user =
        $"Target role: {jobTitle}\n" +
        (partialLine.Length > 0 ? partialLine + "\n" : "") +
        (gapLine.Length > 0 ? gapLine + "\n" : "") +
        "\nCreate a focused learning roadmap for this developer:";

    return new ResumePrompt(system, user);
  }

  // ── Backend role bullet generator ─────────────────────────────────────

  public static ResumePrompt BuildBackendBullets(
      string projectDescription,
      List<string> requiredSkills,
      string jobTitle)
  {
    var system =
        "You are an expert resume writer specialising in backend engineering roles.\n\n" +
        "Task: generate 4–6 strong, ATS-optimised responsibility bullets for a backend developer's " +
        "project entry. Each bullet must:\n" +
        "  • Start with a strong past-tense action verb (Designed, Implemented, Optimised, etc.)\n" +
        "  • Name at least one required skill explicitly by its exact job-posting term\n" +
        "  • Include a quantifier where plausible (e.g. 'reduced latency by ~30%', " +
           "'served 10k+ requests/day', 'cut build time from 8 min to 3 min')\n" +
        "  • Be ≤ 20 words\n" +
        "  • Distribute required skills across bullets — no skill repeated in consecutive lines\n\n" +
        "Format: one bullet per line, no numbering, no preamble. Return bullets only.";

    var user =
        $"Target role: {jobTitle}\n" +
        $"Required skills to mention: {string.Join(", ", requiredSkills)}\n\n" +
        $"Project context:\n{projectDescription}\n\n" +
        "Generate the responsibility bullets:";

    return new ResumePrompt(system, user);
  }

  // ── Shared helpers ────────────────────────────────────────────────────

  /// <summary>
  /// Builds the structured user prompt using the standard template:
  ///   TARGET JOB DESCRIPTION / TARGET ROLE / CANDIDATE RESUME /
  ///   SKILL MATCH ANALYSIS (direct, partial, gaps) / INSTRUCTIONS
  /// Used by Build(), BuildHeaderOnly(), and BuildSingleProjectTranslation().
  /// </summary>
  private static string BuildStructuredUserPrompt(
      JobContext job,
      string resumeText,
      SkillCoverageResult coverage,
      JobAnalysis? jobAnalysis,
      ResumeMetadata? resumeMetadata,
      string instructions)
  {
    var sb = new StringBuilder();

    // Job description — prefer explicit Description, fall back to CombinedText
    // Cap at 3 000 chars so the combined prompt leaves room for a full resume output.
    const int MaxJdChars = 3000;
    var rawJd = !string.IsNullOrWhiteSpace(job.Description)
        ? job.Description
        : job.CombinedText;
    var jobDescription = rawJd.Length > MaxJdChars
        ? rawJd[..MaxJdChars] + "\n[...truncated for brevity]"
        : rawJd;

    sb.AppendLine("TARGET JOB DESCRIPTION:");
    sb.AppendLine(jobDescription);
    sb.AppendLine();

    // Job title
    var jobTitle = string.IsNullOrWhiteSpace(job.Title) ? "Not specified" : job.Title;
    if (!string.IsNullOrWhiteSpace(job.Company))
      jobTitle += $" at {job.Company}";
    sb.AppendLine($"TARGET ROLE: {jobTitle}");
    sb.AppendLine();

    // AI-extracted requirements (optional)
    var analysisBlock = BuildAnalysisBlock(jobAnalysis);
    if (!string.IsNullOrWhiteSpace(analysisBlock))
    {
      sb.AppendLine(analysisBlock.TrimStart('\n'));
      sb.AppendLine();
    }

    // Candidate profile — structured metadata extracted from the resume before the AI call.
    // Gives the AI a concise snapshot of who the candidate is so it can frame bullets
    // at the right seniority level and use domain-appropriate terminology.
    if (resumeMetadata is not null)
    {
      sb.AppendLine("CANDIDATE PROFILE:");
      if (!string.IsNullOrWhiteSpace(resumeMetadata.LatestJobTitle))
        sb.AppendLine($"  Most Recent Role : {resumeMetadata.LatestJobTitle}");
      if (resumeMetadata.TotalYearsExperience.HasValue)
        sb.AppendLine($"  Experience       : ~{resumeMetadata.TotalYearsExperience} years");
      if (!string.IsNullOrWhiteSpace(resumeMetadata.SeniorityLevel))
        sb.AppendLine($"  Seniority        : {resumeMetadata.SeniorityLevel}");
      if (resumeMetadata.Skills.Count > 0)
        sb.AppendLine($"  Current Skills   : {string.Join(", ", resumeMetadata.Skills.Take(20))}");
      if (resumeMetadata.Domains.Count > 0)
        sb.AppendLine($"  Domain Experience: {string.Join(", ", resumeMetadata.Domains)}");
      sb.AppendLine("  → Use this profile to frame experience bullets at the correct seniority.");
      sb.AppendLine("  → Prefer domain-appropriate terminology in summary and bullets.");
      sb.AppendLine();
    }

    // Candidate resume text
    sb.AppendLine("CANDIDATE RESUME:");
    sb.AppendLine(resumeText);
    sb.AppendLine();

    // Dynamically detected section headings from the uploaded resume
    var detectedHeadings = ResumeFormatter.DetectSectionHeadings(resumeText);
    if (detectedHeadings.Count > 0)
    {
      sb.AppendLine("ORIGINAL SECTION HEADINGS (heading names found in the uploaded resume):");
      for (var hi = 0; hi < detectedHeadings.Count; hi++)
        sb.AppendLine($"  {hi + 1}. {detectedHeadings[hi]}");
      sb.AppendLine("  RULES:");
      sb.AppendLine("  → Include EVERY section from the CANDIDATE RESUME — never drop a section or omit its content.");
      sb.AppendLine("  → Use the exact heading names listed above (do not rename them).");
      sb.AppendLine("  → Preserve the original section order.");
      sb.AppendLine("  → Preserve blank lines between sections.");
      sb.AppendLine();
    }

    // Skill match analysis
    sb.AppendLine("SKILL MATCH ANALYSIS:");
    if (coverage.Direct.Count > 0)
      sb.AppendLine($"  DIRECT MATCH SKILLS: {string.Join(", ", coverage.Direct)}");
    if (coverage.Partial.Count > 0)
      sb.AppendLine($"  TRANSFERABLE SKILLS: {string.Join(", ", coverage.Partial)}");
    if (coverage.Gaps.Count > 0)
      sb.AppendLine($"  SKILL GAPS: {string.Join(", ", coverage.Gaps)}");
    sb.AppendLine();

    // Explicit required-skills checklist — forces AI to embed every JD skill.
    // Filter gaps to technical skills only — soft skill phrases (>5 words or
    // containing communication/leadership language) must not appear in the Skills section.
    var technicalGaps = coverage.Gaps
        .Where(IsLikelyTechnicalSkill)
        .Take(12)
        .ToList();

    var allRequired = coverage.Direct
        .Concat(coverage.Partial)
        .Concat(technicalGaps)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
    if (allRequired.Count > 0)
    {
      sb.AppendLine("REQUIRED SKILLS CHECKLIST — every item below must appear in the output resume:");
      sb.AppendLine(string.Join(", ", allRequired));
      sb.AppendLine("  → DIRECT: keep and make prominent in Skills + bullets");
      sb.AppendLine("  → TRANSFERABLE: use the JD terminology (not the old tech name)");
      sb.AppendLine("  → GAP: add the skill name to the SKILLS section in the correct group, AND");
      sb.AppendLine("         weave it naturally into the most relevant project bullet or outline.");
      sb.AppendLine();
    }

    // JD responsibility alignment — drives per-bullet responsibility mapping
    var responsibilities = jobAnalysis?.KeyResponsibilities
        ?? (List<string>?)null;
    if (responsibilities is { Count: > 0 })
    {
      sb.AppendLine("JOB RESPONSIBILITY ALIGNMENT:");
      sb.AppendLine("For EACH responsibility below, apply exactly one of these three actions:");
      sb.AppendLine();
      sb.AppendLine("  ACTION A — MATCH EXISTS: Candidate has a bullet that covers this.");
      sb.AppendLine("    → Rewrite that bullet using the JD's vocabulary. Keep the core activity intact.");
      sb.AppendLine();
      sb.AppendLine("  ACTION B — ADJACENT WORK EXISTS: Candidate did related work but never described it this way.");
      sb.AppendLine("    → Add ONE new bullet in the most relevant experience entry using bridging language:");
      sb.AppendLine("       'Collaborated with...' / 'Participated in...' / 'Supported...' / 'Contributed to...'");
      sb.AppendLine("       'Provided estimates for...' / 'Assisted in...' / 'Coordinated with...'");
      sb.AppendLine("    → Frame it as participation/support, not solo ownership, unless the resume proves otherwise.");
      sb.AppendLine();
      sb.AppendLine("  ACTION C — NO BASIS AT ALL: Candidate has zero relevant experience for this responsibility.");
      sb.AppendLine("    → SKIP. Do NOT add a fabricated bullet. Silence is better than a lie.");
      sb.AppendLine();
      sb.AppendLine("  JD RESPONSIBILITIES TO COVER:");
      foreach (var r in responsibilities.Take(12))
        sb.AppendLine($"    ✓ {r}");
      sb.AppendLine();
      sb.AppendLine("  DECISION GUIDE (use candidate's actual work history to decide A/B/C):");
      sb.AppendLine("    • Built or maintained software in a team  → B covers 'collaborate with developers'");
      sb.AppendLine("    • Attended meetings / sprints / stand-ups → B covers 'provide status updates'");
      sb.AppendLine("    • Wrote code from specs or tickets       → B covers 'transform specifications into code'");
      sb.AppendLine("    • Worked on integrated systems           → B covers 'integrate individual solutions'");
      sb.AppendLine("    • Wrote or ran any tests                 → B covers 'test code and perform debugging'");
      sb.AppendLine("    • Involved in releases or documentation  → B covers 'upgrades / documentation / training'");
      sb.AppendLine();
    }

    // Caller-supplied rewrite instructions
    sb.AppendLine("INSTRUCTIONS:");
    sb.AppendLine(instructions);

    return sb.ToString().TrimEnd();
  }

  private static string BuildAnalysisBlock(JobAnalysis? jobAnalysis)
  {
    if (jobAnalysis is null) return string.Empty;
    if (jobAnalysis.TechSkills.Count == 0 && jobAnalysis.KeyResponsibilities.Count == 0)
      return string.Empty;

    var parts = new List<string>();

    if (jobAnalysis.TechSkills.Count > 0)
      parts.Add("Required Tech Skills:\n" +
          string.Join("\n", jobAnalysis.TechSkills.Select(s => $"  • {s}")));

    if (jobAnalysis.SoftSkills.Count > 0)
      parts.Add("Soft Skills:\n" +
          string.Join("\n", jobAnalysis.SoftSkills.Select(s => $"  • {s}")));

    if (jobAnalysis.KeyResponsibilities.Count > 0)
      parts.Add("Key Responsibilities:\n" +
          string.Join("\n", jobAnalysis.KeyResponsibilities.Select(r => $"  • {r}")));

    if (!string.IsNullOrWhiteSpace(jobAnalysis.YearsRequired))
      parts.Add($"Experience Required: {jobAnalysis.YearsRequired}");

    // Seniority signals — inform tone and framing of rewritten bullets
    var signals = jobAnalysis.SenioritySignals ?? [];
    if (!string.IsNullOrWhiteSpace(jobAnalysis.SeniorityLevel))
      signals = [jobAnalysis.SeniorityLevel, .. signals.Where(s => s != jobAnalysis.SeniorityLevel)];
    if (signals.Count > 0)
      parts.Add($"Seniority / Experience Level: {string.Join(", ", signals)}\n" +
                "  → Frame bullets to match this seniority: leadership, ownership, scale where applicable.");

    // Domain keywords — help the AI use industry-appropriate terminology
    var domain = jobAnalysis.DomainKeywords ?? [];
    if (domain.Count > 0)
      parts.Add($"Industry / Domain: {string.Join(", ", domain)}\n" +
                "  → Use domain-specific terminology naturally in summary and bullets.");

    // Role alignment — the most important block: drives Summary title + bullet framing
    var rm = jobAnalysis.RoleMatch;
    if (rm is not null)
    {
      var alignLine = rm.SeniorityAlignment switch
      {
        "match" => "✓ Seniority matches target role",
        "under" => $"⚠ Candidate is below target seniority ({rm.CandidateSeniority} → {rm.TargetSeniority})",
        "over"  => $"↑ Candidate is more senior than required",
        _       => string.Empty
      };
      var domainLine = rm.DomainAlignment switch
      {
        "match"    => "✓ Domain matches",
        "adjacent" => $"~ Adjacent domain — reframe overlapping work",
        "different"=> $"✗ Different domain — lead with transferable skills",
        _          => string.Empty
      };

      parts.Add(
          $"ROLE ALIGNMENT:\n" +
          $"  Target Role      : {rm.TargetRole}\n" +
          $"  Candidate Role   : {rm.CandidateRole ?? "not detected"}\n" +
          $"  Summary Title    : {rm.SuggestedSummaryTitle}  ← use this in Summary sentence 1\n" +
          (string.IsNullOrWhiteSpace(alignLine)  ? "" : $"  Seniority        : {alignLine}\n") +
          (string.IsNullOrWhiteSpace(domainLine) ? "" : $"  Domain           : {domainLine}\n") +
          $"\n  REFRAME RULES:\n  {rm.ReframeHint}");
    }

    return "\n\n=== AI-EXTRACTED JOB REQUIREMENTS ===\n" + string.Join("\n\n", parts);
  }

  private static string? ExtractMarker(string text, string tag)
  {
    var open = $"[{tag}]";
    var close = $"[/{tag}]";
    var start = text.IndexOf(open, StringComparison.OrdinalIgnoreCase);
    if (start < 0) return null;
    start += open.Length;
    var end = text.IndexOf(close, start, StringComparison.OrdinalIgnoreCase);
    if (end < 0) return null;
    return text[start..end].Trim();
  }

  private static readonly HashSet<string> _softIndicators =
      new(StringComparer.OrdinalIgnoreCase)
      {
        "communication", "verbal", "written", "manage", "management",
        "collaboration", "collaborate", "teamwork", "presentation", "mentor", "mentoring", "mentorship",
        "autonomously", "deliver", "interpersonal", "stakeholder", "leadership skills",
        "cross-functional", "self-starter", "proactive", "organized", "detail-oriented",
        "team player", "problem-solving", "analytical", "strategic", "planning", "ownership",
        "critical thinking", "time management", "fast-paced", "independently", "fast learner",
      };

  /// <summary>
  /// Returns true when a skill is plausibly technical rather than a soft-skill/behavioural phrase.
  /// Prevents the REQUIRED SKILLS CHECKLIST from instructing the AI to add non-technical
  /// phrases to the Skills section.
  /// </summary>
  private static bool IsLikelyTechnicalSkill(string skill)
  {
    if (string.IsNullOrWhiteSpace(skill)) return false;
    var lower = skill.ToLowerInvariant();
    if (_softIndicators.Any(s => lower.Contains(s))) return false;
    return skill.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 5;
  }

  /// <summary>
  /// Validates core inputs for prompt building.
  /// </summary>
  private static void ValidateInputs(JobContext job, string resumeText, SkillCoverageResult coverage)
  {
    if (job == null)
      throw new InvalidJobContextException("Job context cannot be null");

    if (string.IsNullOrWhiteSpace(job.Title) && string.IsNullOrWhiteSpace(job.Description))
      throw new InvalidJobContextException("Job must have either a title or description");

    if (string.IsNullOrWhiteSpace(resumeText))
      throw new InvalidResumeException("Resume text cannot be null or empty");

    if (coverage == null)
      throw new SkillCoverageException("Skill coverage result cannot be null");
  }

}

public record ResumePrompt(string SystemPrompt, string UserPrompt);

/// <summary>
/// User-defined skill showcase profile loaded from UserSettings.
/// Primary skills are always front-loaded; secondary skills are woven throughout.
/// </summary>
public record UserSkillProfile(
    List<string> PrimarySkills,
    List<string> SecondarySkills,
    string?      PreferredJobTitle = null)
{
  public bool HasSkills => PrimarySkills.Count > 0 || SecondarySkills.Count > 0;
  public string PrimaryLine   => string.Join(", ", PrimarySkills);
  public string SecondaryLine => string.Join(", ", SecondarySkills);
}
