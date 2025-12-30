using SpeechApp.Models.Common;

namespace SpeechApp.Models;

public enum UserRole 
{ 
    User = 0, 
    Admin = 1 
}

public class User : BaseEntity
{
  public string Username { get; set; } = string.Empty;
  public string PasswordHash { get; set; } = string.Empty;
  public UserRole Role { get; set; } = UserRole.User;
  public string? RefreshToken { get; set; }
  public DateTime? RefreshTokenExpiryTime { get; set; }
}