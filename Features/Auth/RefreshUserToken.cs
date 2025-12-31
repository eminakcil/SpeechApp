using MediatR;
using Microsoft.EntityFrameworkCore;
using SpeechApp.Data;
using SpeechApp.DTOs.Auth;
using SpeechApp.Models.Common;
using SpeechApp.Services.Auth;

namespace SpeechApp.Features.Auth;

public record RefreshTokenCommand(string RefreshToken) : IRequest<IServiceResult>;

public class RefreshTokenHandler(AppDbContext context, ITokenService tokenService)
    : IRequestHandler<RefreshTokenCommand, IServiceResult>
{
    public async Task<IServiceResult> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken
    )
    {
        var user = await context.Users.FirstOrDefaultAsync(
            u => u.RefreshToken == request.RefreshToken,
            cancellationToken
        );

        if (user == null)
            return Result<LoginResponse>.Failure("Geçersiz refresh token.", 401);

        if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return Result<LoginResponse>.Failure("Refresh token süresi dolmuş.", 401);

        var response = await tokenService.CreateAuthResponseAsync(user, cancellationToken);

        return Result<LoginResponse>.Success(response);
    }
}
