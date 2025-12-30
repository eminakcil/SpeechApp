using SpeechApp.DTOs.Auth;
using SpeechApp.Models.Common;

namespace SpeechApp.Services.Auth;

public interface IAuthService
{
    Task<Result<LoginResponse>> Login(LoginRequest request);
    Task<Result<RegisterResponse>> Register(RegisterRequest request);
    Task<Result<LoginResponse>> RefreshToken(RefreshTokenRequest request);
}
