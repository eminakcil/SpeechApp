using SpeechApp.Models;

public interface ITokenService
{
    string CreateAccessToken(User user, DateTime expires);
    string GenerateRandomToken();
}
