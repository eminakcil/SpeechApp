using SpeechApp.Handlers;

namespace Microsoft.Extensions.DependencyInjection;

public static class BusinessExtensions
{
  public static IServiceCollection AddBusinessServices(this IServiceCollection services)
  {
    services.AddExceptionHandler<GlobalExceptionHandler>();
    services.AddProblemDetails();
    return services;
  }
}