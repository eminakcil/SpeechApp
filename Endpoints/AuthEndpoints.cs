using FluentValidation;
using SpeechApp.DTOs.Auth;
using SpeechApp.Services.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost(
            "/api/auth/login",
            async (
                LoginRequest request,
                IAuthService authService,
                IValidator<LoginRequest> validator
            ) =>
            {
                var validationResult = await validator.ValidateAsync(request);
                if (!validationResult.IsValid)
                    return Results.ValidationProblem(validationResult.ToDictionary());

                var result = await authService.Login(request);

                if (!result.IsSuccess)
                    return Results.Json(
                        new { error = result.Error },
                        statusCode: result.StatusCode
                    );

                return Results.Ok(result.Value);
            }
        );

        app.MapPost(
            "/api/auth/register",
            async (
                RegisterRequest request,
                IAuthService authService,
                IValidator<RegisterRequest> validator
            ) =>
            {
                var validationResult = await validator.ValidateAsync(request);
                if (!validationResult.IsValid)
                    return Results.ValidationProblem(validationResult.ToDictionary());

                var result = await authService.Register(request);

                if (!result.IsSuccess)
                    return Results.Json(
                        new { error = result.Error },
                        statusCode: result.StatusCode
                    );

                return Results.Created($"/api/users/{result.Value!.UserId}", result.Value);
            }
        );

        app.MapPost(
            "/api/auth/refresh",
            async (
                RefreshTokenRequest request,
                IAuthService authService,
                IValidator<RefreshTokenRequest> validator
            ) =>
            {
                var validationResult = await validator.ValidateAsync(request);
                if (!validationResult.IsValid)
                    return Results.ValidationProblem(validationResult.ToDictionary());

                var result = await authService.RefreshToken(request);

                if (!result.IsSuccess)
                    return Results.Json(
                        new { error = result.Error },
                        statusCode: result.StatusCode
                    );

                return Results.Ok(result.Value);
            }
        );
    }
}
