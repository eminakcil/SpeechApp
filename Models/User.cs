using SpeechApp.Models.Common;

namespace SpeechApp.Models;

public enum UserRole
{
    User = 0,
    Admin = 1,
}

public class User : BaseEntity
{
    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; } = UserRole.User;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    private User() { }

    public User(string username, string passwordHash, UserRole role = UserRole.User)
    {
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
    }
}
