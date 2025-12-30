using System.Security.Claims;
using SpeechApp.Models;

public interface ITokenService
{
    string CreateToken(User user, DateTime expires, string type);
    ClaimsPrincipal? GetPrincipalFromToken(string token);
}