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

        app.UseExceptionHandler();

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapApiEndpoints();

        return app;
    }
}
