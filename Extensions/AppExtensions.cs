using SpeechApp.Endpoints;

namespace Microsoft.AspNetCore.Builder;

public static class AppExtensions
{
  public static WebApplication ConfigurePipeline(this WebApplication app)
  {
    if (app.Environment.IsDevelopment())
    {
      app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    app.UseExceptionHandler();

    app.MapApiEndpoints();

    app.UseAuthentication();
    app.UseAuthorization();

    return app;
  }
}