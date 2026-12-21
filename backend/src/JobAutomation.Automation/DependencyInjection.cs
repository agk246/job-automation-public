using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Automation.Services;
using Microsoft.Extensions.DependencyInjection;

namespace JobAutomation.Automation;

public static class DependencyInjection
{
  public static IServiceCollection AddAutomation(this IServiceCollection services)
  {
    services.AddScoped<IAutomationService, PlaywrightAutomationService>();
    return services;
  }
}
