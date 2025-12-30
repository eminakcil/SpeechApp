using FluentValidation;
using SpeechApp.DTOs.Auth;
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
        catch (UnauthorizedAccessException)
        {
          return Results.Unauthorized();
        }
      });

    app.MapPost("/api/auth/register", async (
      RegisterRequest request,
      IAuthService authService,
      IValidator<RegisterRequest> validator) =>
    {
      var validationResult = await validator.ValidateAsync(request);
      if (!validationResult.IsValid)
        return Results.ValidationProblem(validationResult.ToDictionary());

      var response = await authService.Register(request);

      return Results.Created($"/api/users/{response.UserId}", response);
    });

    app.MapPost("/api/auth/refresh", async (
      RefreshTokenRequest request,
      IAuthService authService,
      IValidator<RefreshTokenRequest> validator) =>
    {
      var validationResult = await validator.ValidateAsync(request);
      if (!validationResult.IsValid)
        return Results.ValidationProblem(validationResult.ToDictionary());

      var response = await authService.RefreshToken(request);
      return Results.Ok(response);
    });
  }
}