using MediatR;
using SpeechApp.DTOs.Auth;
using SpeechApp.Features.Auth;
using SpeechApp.Filters;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost(
                "/api/auth/login",
                async (LoginRequest request, IMediator mediator) =>
                {
                    return await mediator.Send(
                        new LoginCommand(request.Username, request.Password)
                    );
                }
            )
            .AddEndpointFilter<ValidationFilter<LoginRequest>>()
            .AddEndpointFilter<ResultFilter>();

        app.MapPost(
                "/api/auth/register",
                async (RegisterRequest request, IMediator mediator) =>
                {
                    return await mediator.Send(
                        new RegisterCommand(request.Username, request.Password)
                    );
                }
            )
            .AddEndpointFilter<ValidationFilter<RegisterRequest>>()
            .AddEndpointFilter<ResultFilter>();

        app.MapPost(
                "/api/auth/refresh",
                async (RefreshTokenRequest request, IMediator mediator) =>
                {
                    return await mediator.Send(new RefreshTokenCommand(request.RefreshToken));
                }
            )
            .AddEndpointFilter<ValidationFilter<RefreshTokenRequest>>()
            .AddEndpointFilter<ResultFilter>();
    }
}
