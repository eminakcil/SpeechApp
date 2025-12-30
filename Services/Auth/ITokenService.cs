using SpeechApp.Models;

public interface ITokenService
{
    string CreateAccessToken(User user);
    string GenerateRandomToken();
}
