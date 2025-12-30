using FluentValidation;
using SpeechApp.DTOs.Auth;

namespace SpeechApp.Validators.Auth;


public class RegisterValidator : AbstractValidator<RegisterRequest>
{
  public RegisterValidator()
  {
    RuleFor(x => x.Username).NotEmpty().MinimumLength(3);
    RuleFor(x => x.Password).NotEmpty().MinimumLength(6)
        .WithMessage("Şifre en az 6 karakter olmalıdır.");
  }
}