using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SpeechApp.Data;
using SpeechApp.DTOs.Auth;
using SpeechApp.Models;
using SpeechApp.Models.Common;

namespace SpeechApp.Services.Auth;

public class AuthService(
    AppDbContext context,
    ITokenService tokenService,
    IPasswordHasher passwordHasher,
    IConfiguration configuration
) : IAuthService
{
    public async Task<Result<LoginResponse>> Login(LoginRequest request)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            return Result<LoginResponse>.Failure(
                "Kullanıcı adı veya şifre hatalı.",
                StatusCodes.Status401Unauthorized
            );

        var response = await GenerateAuthTokens(user);
        return Result<LoginResponse>.Success(response);
    }

    public async Task<Result<RegisterResponse>> Register(RegisterRequest request)
    {
        var exists = await context.Users.AnyAsync(u => u.Username == request.Username);
        if (exists)
            return Result<RegisterResponse>.Failure(
                "Kullanıcı adı zaten kullanımda.",
                StatusCodes.Status409Conflict
            );

        var user = request.Adapt<User>();

        user.PasswordHash = passwordHasher.HashPassword(request.Password);

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return Result<RegisterResponse>.Success(
            new RegisterResponse("Kayıt başarılı.", user.Id),
            201
        );
    }

    public async Task<Result<LoginResponse>> RefreshToken(RefreshTokenRequest request)
    {
        var user = await context.Users.FirstOrDefaultAsync(u =>
            u.RefreshToken == request.RefreshToken
        );

        if (user == null)
            return Result<LoginResponse>.Failure("Geçersiz refresh token.", 401);

        if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return Result<LoginResponse>.Failure(
                "Refresh token süresi dolmuş, lütfen tekrar giriş yapın.",
                401
            );

        var response = await GenerateAuthTokens(user);

        return Result<LoginResponse>.Success(response);
    }

    private async Task<LoginResponse> GenerateAuthTokens(User user)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var accessExpires = DateTime.UtcNow.AddMinutes(
            double.Parse(jwtSettings["AccessTokenExpirationMinutes"]!)
        );
        var refreshExpires = DateTime.UtcNow.AddDays(
            double.Parse(jwtSettings["RefreshTokenExpirationDays"]!)
        );

        var accessToken = tokenService.CreateAccessToken(user, accessExpires);
        var refreshToken = tokenService.GenerateRandomToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = refreshExpires;
        await context.SaveChangesAsync();

        return new LoginResponse(accessToken, refreshToken, user.Username);
    }
}
