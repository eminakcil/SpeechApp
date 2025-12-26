namespace SpeechApp.DTOs;

public record LoginRequest(string Username, string Password);
public record LoginResponse(string AccessToken, string Username);