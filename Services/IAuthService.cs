using SpeechApp.DTOs;

namespace SpeechApp.Services;

public interface IAuthService
{
  Task<LoginResponse> Login(LoginRequest request);
}