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

public class AuthService : IAuthService
{
  private readonly AppDbContext _context;
  private readonly IConfiguration _configuration;

  public AuthService(AppDbContext context, IConfiguration configuration)
  {
    _context = context;
    _configuration = configuration;
  }

  public async Task<LoginResponse> Login(LoginRequest request)
  {
    var user = await _context.Users
      .AsNoTracking()
      .FirstOrDefaultAsync(u => u.Username == request.Username);

    // Kullanıcı var mı ve şifre doğru mu? (BCrypt kontrolü)
    if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
      throw new UnauthorizedAccessException("Kullanıcı adı veya şifre hatalı.");

    var token = GenerateJwtToken(user);
    return new LoginResponse(token, user.Username);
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

  private string GenerateJwtToken(User user)
  {
    var jwtSettings = _configuration.GetSection("JwtSettings");
    var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]!);

    var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

    var tokenDescriptor = new SecurityTokenDescriptor
    {
      Subject = new ClaimsIdentity(claims),
      Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["AccessTokenExpirationMinutes"]!)),
      SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
      Issuer = jwtSettings["Issuer"],
      Audience = jwtSettings["Audience"]
    };

    var tokenHandler = new JwtSecurityTokenHandler();
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
  }
}