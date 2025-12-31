using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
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
            .AddEndpointFilter<ResultFilter>();

        app.MapPost(
                "/api/auth/refresh",
                async (RefreshTokenRequest request, IMediator mediator) =>
                {
                    return await mediator.Send(new RefreshTokenCommand(request.RefreshToken));
                }
            )
            .AddEndpointFilter<ResultFilter>();

        app.MapPost(
                "/api/auth/logout",
                async (HttpContext context, [FromServices] IMediator mediator) =>
                {
                    var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (
                        string.IsNullOrEmpty(userIdClaim)
                        || !Guid.TryParse(userIdClaim, out var userId)
                    )
                        return Results.Unauthorized();

                    var result = await mediator.Send(new LogoutCommand(userId));
                    return Results.Ok(result);
                }
            )
            .RequireAuthorization()
            .AddEndpointFilter<ResultFilter>();
    }
}
