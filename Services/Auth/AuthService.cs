using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SpeechApp.Data;
using SpeechApp.DTOs.Auth;
using SpeechApp.Models;

namespace SpeechApp.Services.Auth;

public class AuthService(AppDbContext context, IConfiguration configuration, ITokenService tokenService) : IAuthService
{

  private readonly AppDbContext _context = context;
  private readonly IConfiguration _configuration = configuration;
  private readonly ITokenService _tokenService = tokenService;

  public async Task<LoginResponse> Login(LoginRequest request)
  {
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
    if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
      throw new UnauthorizedAccessException("Kullanıcı adı veya şifre hatalı.");

    return await GenerateAuthTokens(user);
  }

  public async Task<LoginResponse> RefreshToken(RefreshTokenRequest request)
  {
    var principal = _tokenService.GetPrincipalFromToken(request.RefreshToken)
        ?? throw new UnauthorizedAccessException("Geçersiz refresh token.");

    var type = principal.Claims.FirstOrDefault(c => c.Type == "token_type")?.Value;
    if (type != "refresh") throw new UnauthorizedAccessException("Geçersiz token tipi.");

    var userIdClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

    if (!Guid.TryParse(userIdClaim, out var userGuid))
      throw new UnauthorizedAccessException("Invalid user identifier in token.");

    var user = await _context.Users.FirstOrDefaultAsync(u =>
        u.Id == userGuid && u.RefreshToken == request.RefreshToken);

    if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
      throw new UnauthorizedAccessException("Token bulunamadı veya süresi dolmuş.");

    return await GenerateAuthTokens(user);
  }

  private async Task<LoginResponse> GenerateAuthTokens(User user)
  {
    var jwtSettings = _configuration.GetSection("JwtSettings");
    var accessExpires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["AccessTokenExpirationMinutes"]!));
    var refreshExpires = DateTime.UtcNow.AddDays(double.Parse(jwtSettings["RefreshTokenExpirationDays"]!));

    var accessToken = _tokenService.CreateToken(user, accessExpires, "access");
    var refreshToken = _tokenService.CreateToken(user, refreshExpires, "refresh");

    user.RefreshToken = refreshToken;
    user.RefreshTokenExpiryTime = refreshExpires;
    await _context.SaveChangesAsync();

    return new LoginResponse(accessToken, refreshToken, user.Username);
  }

  public async Task<RegisterResponse> Register(RegisterRequest request)
  {
    var exists = await _context.Users.AnyAsync(u => u.Username == request.Username);
    if (exists)
      throw new InvalidOperationException("Kullanıcı adı zaten kullanımda.");

    var user = request.Adapt<User>();

    var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
    user.PasswordHash = passwordHash;

    _context.Users.Add(user);
    await _context.SaveChangesAsync();

    return new RegisterResponse("Kayıt başarıyla tamamalandı.", user.Id);
  }
}