using FluentValidation;
using SpeechApp.DTOs;
using SpeechApp.Services.Auth;

public static class AuthEndpoints
{
  public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
  {
    app.MapPost("/api/auth/login", async (LoginRequest request, IAuthService authService, IValidator<LoginRequest> validator) =>
      {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
          return Results.ValidationProblem(validationResult.ToDictionary());

        try
        {
          var response = await authService.Login(request);
          return Results.Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
          return Results.Unauthorized();
        }
      });
  }
}