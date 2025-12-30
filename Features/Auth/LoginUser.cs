using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SpeechApp.Configurations;
using SpeechApp.Data;
using SpeechApp.DTOs.Auth;
using SpeechApp.Models.Common;
using SpeechApp.Services.Auth;

namespace SpeechApp.Features.Auth;

public record LoginCommand(string Username, string Password) : IRequest<IServiceResult>;

public class LoginHandler(
    AppDbContext context,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IOptions<JwtSettings> jwtOptions
) : IRequestHandler<LoginCommand, IServiceResult>
{
    public async Task<IServiceResult> Handle(
        LoginCommand request,
        CancellationToken cancellationToken
    )
    {
        var user = await context.Users.FirstOrDefaultAsync(
            u => u.Username == request.Username,
            cancellationToken
        );

        if (user == null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            return Result<LoginResponse>.Failure("Kullanıcı adı veya şifre hatalı.", 401);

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
