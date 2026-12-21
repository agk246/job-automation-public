using System;
using System.Collections.Generic;
using System.Text;

namespace JobAutomation.Application.AI.Context
{
 
  public class ResumeContextHooks
  {
    public string Version { get; init; } = "1.0";

    public List<string> SkillGroups { get; init; } = [];

    public Dictionary<string, string> NormalizationMap { get; init; } = [];

    public Dictionary<string, List<string>> TransferableSkills { get; init; } = [];

    public Dictionary<string, double> SkillWeights { get; init; } = [];

    public OptimizationSettings Optimization { get; init; } = new();
  }

  public class OptimizationSettings
  {
    public int TargetScore { get; init; }

    public int MaxAttempts { get; init; }
  }
}
