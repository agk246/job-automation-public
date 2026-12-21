using JobAutomation.Application.Resume.Pipeline;

namespace JobAutomation.Application.Common.Interfaces;

public interface IAIService
{
  Task<string> GenerateCoverLetterAsync(string jobDescription, string resumeText, CancellationToken ct = default);
  Task<int> ComputeMatchScoreAsync(string jobDescription, string resumeText, CancellationToken ct = default);
  Task<string> TailorResumeAsync(string jobDescription, string resumeText, CancellationToken ct = default);

  /// <summary>Runs the full ATS optimization pipeline with a pre-built prompt.</summary>
  Task<string> OptimizeResumeAsync(string systemPrompt, string userPrompt, CancellationToken ct = default);

  /// <summary>
  /// Extracts structured skills and role requirements from a job posting.
  /// Returns a JobAnalysis with TechSkills, SoftSkills, and Responsibilities lists.
  /// </summary>
  Task<JobAnalysis> AnalyzeJobAsync(string jobText, CancellationToken ct = default);

  /// <summary>
  /// AI-powered structured extraction of a job posting into the pipeline's canonical
  /// JobExtractionResult shape (TechnicalSkills, Tools, SoftSkills, Responsibilities).
  /// Feeds directly into ResumeSkillMapper for evidence-based coverage scoring.
  /// </summary>
  Task<JobExtractionResult> ExtractJobAsync(string jobText, CancellationToken ct = default);

  /// <summary>
  /// Classifies a flat list of skills into structured categories
  /// (Language, Framework, Database, Cloud, DevOps, AI, Tool, Testing, Architecture, Messaging, Other).
  /// Returns a ClassifiedSkill per input skill.
  /// </summary>
  Task<List<ClassifiedSkill>> ClassifySkillsAsync(List<string> skills, CancellationToken ct = default);

  /// <summary>
  /// Generates a structured learning roadmap for skills the candidate is missing.
  /// Returns a Markdown string with ordered steps, resources, and estimated effort.
  /// </summary>
  Task<string> GenerateSkillLearningRoadmapAsync(
      List<string> gapSkills,
      List<string> partialSkills,
      string jobTitle,
      CancellationToken ct = default);

  /// <summary>
  /// Generates strong, ATS-optimised responsibility bullets for a backend role.
  /// Takes a project description + required skills and returns ready-to-paste bullets.
  /// </summary>
  Task<string> GenerateBackendBulletsAsync(
      string projectDescription,
      List<string> requiredSkills,
      string jobTitle,
      CancellationToken ct = default);

  /// <summary>
  /// Converts a text phrase into a semantic embedding vector using OpenAI
  /// text-embedding-3-small. Two phrases with similar meaning will have vectors
  /// that point in similar directions (high cosine similarity).
  ///
  /// Used by the semantic skill matcher to upgrade GAP skills to PARTIAL/DIRECT
  /// when the resume expresses the same concept in different words.
  ///
  /// Returns null when the API call fails — callers must handle gracefully.
  /// </summary>
  Task<float[]?> GenerateEmbeddingAsync(string text, CancellationToken ct = default);

  /// <summary>
  /// Batch variant — converts multiple texts to embedding vectors in a single API call.
  /// Returns a dictionary keyed by text (OrdinalIgnoreCase). Missing entries had API failures.
  /// </summary>
  Task<Dictionary<string, float[]>> GenerateEmbeddingsBatchAsync(
      IEnumerable<string> texts, CancellationToken ct = default);
}

public record JobAnalysis(
  List<string>     TechSkills,
  List<string>     SoftSkills,
  List<string>     KeyResponsibilities,
  string           YearsRequired,
  string           SeniorityLevel,
  List<string>?    DomainKeywords   = null,
  List<string>?    SenioritySignals = null,
  RoleMatchResult? RoleMatch        = null);
