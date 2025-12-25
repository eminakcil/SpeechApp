namespace Microsoft.Extensions.DependencyInjection;

public static class IntegrationExtensions
{
  public static IServiceCollection AddIntegrationServices(this IServiceCollection services)
  {
    services.AddOpenApi();
    return services;
  }
}