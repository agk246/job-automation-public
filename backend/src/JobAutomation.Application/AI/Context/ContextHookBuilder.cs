using System.Text.Json;
using JobAutomation.Application.Resume.Pipeline;

namespace JobAutomation.Application.AI.Context;

public class ContextHookBuilder
{
  public ResumeContextHooks Build()
  {
    return new ResumeContextHooks
    {
      SkillGroups =
        [
            "Languages",
            "Frameworks",
            "Databases",
            "Cloud & DevOps",
            "Security",
            "Testing",
            "Tools"
        ],

      // Omit NormalizationMap and TransferableSkills — they are large static dicts
      // (50k+ chars) that inflate input tokens and cause output truncation.
      // The pipeline already applies these directly via DB lookups + static maps.
      NormalizationMap   = [],
      TransferableSkills = [],

      SkillWeights =
            [],

      Optimization =
            new OptimizationSettings
            {
              TargetScore = ResumeOptimizationTrainer.TargetScore,
              MaxAttempts = ResumeOptimizationTrainer.MaxAttempts
            }
    };
  }

  public string BuildJson()
  {
    var hooks = Build();

    return JsonSerializer.Serialize(
        hooks,
        new JsonSerializerOptions
        {
          WriteIndented = false
        });
  }
}
