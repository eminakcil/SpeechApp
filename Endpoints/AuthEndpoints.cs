using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpeechApp.DTOs.Auth;
using SpeechApp.Features.Auth;
using SpeechApp.Filters;
using SpeechApp.Models.Common;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").AddEndpointFilter<ResultFilter>();

        group.MapPost(
            "/login",
            async Task<IServiceResult> (LoginRequest request, IMediator mediator) =>
                await mediator.Send(new LoginCommand(request.Username, request.Password))
        );

        group.MapPost(
            "/register",
            async Task<IServiceResult> (RegisterRequest request, IMediator mediator) =>
                await mediator.Send(new RegisterCommand(request.Username, request.Password))
        );

        group.MapPost(
            "/refresh",
            async Task<IServiceResult> (RefreshTokenRequest request, IMediator mediator) =>
                await mediator.Send(new RefreshTokenCommand(request.RefreshToken))
        );

        group
            .MapPost(
                "/logout",
                async Task<IServiceResult> (
                    HttpContext context,
                    [FromServices] IMediator mediator
                ) =>
                {
                    var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (
                        string.IsNullOrEmpty(userIdClaim)
                        || !Guid.TryParse(userIdClaim, out var userId)
                    )
                        return Result.Failure("Yetkisiz erişim veya geçersiz token.", 401);

                    return await mediator.Send(new LogoutCommand(userId));
                }
            )
            .RequireAuthorization();
    }
}
