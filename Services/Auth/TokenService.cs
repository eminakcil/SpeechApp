using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SpeechApp.Configurations;
using SpeechApp.Data;
using SpeechApp.DTOs.Auth;
using SpeechApp.Models;

namespace SpeechApp.Services.Auth;

public class TokenService(IOptions<JwtSettings> jwtOptions, AppDbContext context) : ITokenService
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    public string CreateAccessToken(User user)
    {
        var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret!);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
        };

        var accessExpires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = accessExpires,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature
            ),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public async Task<LoginResponse> CreateAuthResponseAsync(User user, CancellationToken ct)
    {
        var accessToken = CreateAccessToken(user);
        var refreshToken = GenerateRandomToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(
            jwtOptions.Value.RefreshTokenExpirationDays
        );

        await context.SaveChangesAsync(ct);

        return new LoginResponse(accessToken, refreshToken, user.Username);
    }

    public string GenerateRandomToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}
