using SpeechApp.DTOs.Auth;

namespace SpeechApp.Services.Auth;

public interface IAuthService
{
  Task<LoginResponse> Login(LoginRequest request);
  Task<RegisterResponse> Register(RegisterRequest request);
  Task<LoginResponse> RefreshToken(RefreshTokenRequest request);
}