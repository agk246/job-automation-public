using JobAutomation.AI.Services;
using JobAutomation.Application.AI.Context;
using JobAutomation.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace JobAutomation.AI;

public static class DependencyInjection
{
  public static IServiceCollection AddAIServices(
      this IServiceCollection services,
      IConfiguration config)
  {
    var apiKey         = config["OpenAI:ApiKey"]!;
    var model          = config["OpenAI:Model"]          ?? "gpt-4o-mini";
    var embeddingModel = config["OpenAI:EmbeddingModel"] ?? "text-embedding-ada-002";

    // Phase 1: OpenAI
    // Phase 2+: swap to Azure OpenAI — .AddAzureOpenAIChatCompletion(...)
    services.AddKernel()
        .AddOpenAIChatCompletion(model, apiKey)
        .AddOpenAIEmbeddingGenerator(embeddingModel, apiKey);

    services.AddScoped<IAIService, SemanticKernelAIService>();
    services.AddSingleton<ContextHookBuilder>();
    services.AddSingleton<HookCache>();
    // Expose the resolved embedding model name so SemanticSkillMatcher
    // can use the same string as the DB cache key.
    services.AddSingleton(new EmbeddingOptions(embeddingModel));

    return services;
  }
}
