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
                    return await authService.Login(request);
                }
            )
            .AddEndpointFilter<ValidationFilter<LoginRequest>>()
            .AddEndpointFilter<ResultFilter>();

        app.MapPost(
                "/api/auth/register",
                async (RegisterRequest request, IAuthService authService) =>
                {
                    return await authService.Register(request);
                }
            )
            .AddEndpointFilter<ValidationFilter<RegisterRequest>>()
            .AddEndpointFilter<ResultFilter>();

        app.MapPost(
                "/api/auth/refresh",
                async (RefreshTokenRequest request, IAuthService authService) =>
                {
                    return await authService.RefreshToken(request);
                }
            )
            .AddEndpointFilter<ValidationFilter<RefreshTokenRequest>>()
            .AddEndpointFilter<ResultFilter>();
    }
}
