using SpeechApp.DTOs;

namespace SpeechApp.Services.Auth;

public interface IAuthService
{
  Task<LoginResponse> Login(LoginRequest request);
}