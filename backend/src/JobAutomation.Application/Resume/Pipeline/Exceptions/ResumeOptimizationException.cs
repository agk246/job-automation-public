namespace JobAutomation.Application.Resume.Pipeline.Exceptions;

/// <summary>
/// Base exception for resume optimization pipeline failures.
/// </summary>
public class ResumeOptimizationException : Exception
{
  public string? ErrorCode { get; set; }
  public Dictionary<string, object>? Context { get; set; }

  public ResumeOptimizationException(string message, string? errorCode = null, Exception? innerException = null)
      : base(message, innerException)
  {
    ErrorCode = errorCode;
  }

  public ResumeOptimizationException(string message, Dictionary<string, object> context, Exception? innerException = null)
      : base(message, innerException)
  {
    Context = context;
  }
}

/// <summary>
/// Thrown when prompt building fails.
/// </summary>
public class PromptBuildException : ResumeOptimizationException
{
  public PromptBuildException(string message, Exception? innerException = null)
      : base($"Prompt build failed: {message}", "PROMPT_BUILD_ERROR", innerException) { }
}

/// <summary>
/// Thrown when job context validation fails.
/// </summary>
public class InvalidJobContextException : ResumeOptimizationException
{
  public InvalidJobContextException(string message, Exception? innerException = null)
      : base($"Invalid job context: {message}", "INVALID_JOB_CONTEXT", innerException) { }
}

/// <summary>
/// Thrown when resume parsing or validation fails.
/// </summary>
public class InvalidResumeException : ResumeOptimizationException
{
  public InvalidResumeException(string message, Exception? innerException = null)
      : base($"Invalid resume: {message}", "INVALID_RESUME", innerException) { }
}

/// <summary>
/// Thrown when skill coverage analysis fails.
/// </summary>
public class SkillCoverageException : ResumeOptimizationException
{
  public SkillCoverageException(string message, Exception? innerException = null)
      : base($"Skill coverage analysis failed: {message}", "SKILL_COVERAGE_ERROR", innerException) { }
}

/// <summary>
/// Thrown when response parsing fails.
/// </summary>
public class ResponseParsingException : ResumeOptimizationException
{
  public ResponseParsingException(string message, Exception? innerException = null)
      : base($"Response parsing failed: {message}", "RESPONSE_PARSE_ERROR", innerException) { }
}
