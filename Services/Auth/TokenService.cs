using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SpeechApp.Models;

public class TokenService(IConfiguration configuration) : ITokenService
{
  private readonly IConfiguration _configuration = configuration;

  public string CreateToken(User user, DateTime expires, string type)
  {
    var jwtSettings = _configuration.GetSection("JwtSettings");
    var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]!);

    var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("token_type", type)
        };

    if (type == "access")
    {
      claims.Add(new Claim(ClaimTypes.Name, user.Username));
      claims.Add(new Claim(ClaimTypes.Role, user.Role.ToString()));
    }

    var tokenDescriptor = new SecurityTokenDescriptor
    {
      Subject = new ClaimsIdentity(claims),
      Expires = expires,
      SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
      Issuer = jwtSettings["Issuer"],
      Audience = jwtSettings["Audience"]
    };

    var tokenHandler = new JwtSecurityTokenHandler();
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
  }

  public ClaimsPrincipal? GetPrincipalFromToken(string token)
  {
    var jwtSettings = _configuration.GetSection("JwtSettings");
    var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]!);

    var tokenHandler = new JwtSecurityTokenHandler();
    try
    {
      return tokenHandler.ValidateToken(token, new TokenValidationParameters
      {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
      }, out _);
    }
    catch { return null; }
  }
}