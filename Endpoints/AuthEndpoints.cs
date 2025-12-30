using FluentValidation;
using SpeechApp.DTOs.Auth;
using SpeechApp.Filters;
using SpeechApp.Services.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost(
                "/api/auth/login",
                async (LoginRequest request, IAuthService authService) =>
                {
                    var result = await authService.Login(request);

                    if (!result.IsSuccess)
                        return Results.Json(
                            new { error = result.Error },
                            statusCode: result.StatusCode
                        );

                    return Results.Ok(result.Value);
                }
            )
            .AddEndpointFilter<ValidationFilter<LoginRequest>>();

        app.MapPost(
                "/api/auth/register",
                async (RegisterRequest request, IAuthService authService) =>
                {
                    var result = await authService.Register(request);

                    if (!result.IsSuccess)
                        return Results.Json(
                            new { error = result.Error },
                            statusCode: result.StatusCode
                        );

                    return Results.Created($"/api/users/{result.Value!.UserId}", result.Value);
                }
            )
            .AddEndpointFilter<ValidationFilter<RegisterRequest>>();

        app.MapPost(
                "/api/auth/refresh",
                async (RefreshTokenRequest request, IAuthService authService) =>
                {
                    var result = await authService.RefreshToken(request);

                    if (!result.IsSuccess)
                        return Results.Json(
                            new { error = result.Error },
                            statusCode: result.StatusCode
                        );

                    return Results.Ok(result.Value);
                }
            )
            .AddEndpointFilter<ValidationFilter<RefreshTokenRequest>>();
    }
}
