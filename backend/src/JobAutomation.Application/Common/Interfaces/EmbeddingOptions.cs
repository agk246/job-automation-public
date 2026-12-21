namespace JobAutomation.Application.Common.Interfaces;

/// <summary>
/// Carries embedding configuration into the Application layer without
/// a direct dependency on the AI project.
/// </summary>
public sealed record EmbeddingOptions(string ModelName);
