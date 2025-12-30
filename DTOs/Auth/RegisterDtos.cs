namespace SpeechApp.DTOs.Auth;

public record RegisterRequest(string Username, string Password);
public record RegisterResponse(string Message, Guid UserId);