using FluentValidation;
using SpeechApp.DTOs.Auth;

namespace SpeechApp.Validators.Auth;


public class RefreshTokenValidator : AbstractValidator<RefreshTokenRequest>
{
  public RefreshTokenValidator()
  {
    RuleFor(x => x.RefreshToken).NotEmpty();
  }
}