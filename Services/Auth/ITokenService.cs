using SpeechApp.DTOs.Auth;
using SpeechApp.Models;

namespace SpeechApp.Services.Auth;

public interface ITokenService
{
    string CreateAccessToken(User user);
    string GenerateRandomToken();

    Task<LoginResponse> CreateAuthResponseAsync(User user, CancellationToken ct);
}
