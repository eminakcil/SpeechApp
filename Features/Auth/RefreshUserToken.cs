using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SpeechApp.Configurations;
using SpeechApp.Data;
using SpeechApp.DTOs.Auth;
using SpeechApp.Models.Common;

namespace SpeechApp.Features.Auth;

public record RefreshTokenCommand(string RefreshToken) : IRequest<IServiceResult>;

public class RefreshTokenHandler(
    AppDbContext context,
    ITokenService tokenService,
    IOptions<JwtSettings> jwtOptions
) : IRequestHandler<RefreshTokenCommand, IServiceResult>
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

        var accessToken = tokenService.CreateAccessToken(user);
        var refreshToken = tokenService.GenerateRandomToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(
            jwtOptions.Value.RefreshTokenExpirationDays
        );

        await context.SaveChangesAsync(cancellationToken);

        return Result<LoginResponse>.Success(
            new LoginResponse(accessToken, refreshToken, user.Username)
        );
    }
}
