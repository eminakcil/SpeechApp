using FluentValidation;
using SpeechApp.DTOs.Auth;

namespace SpeechApp.Validators.Auth;

public class LoginValidator : AbstractValidator<LoginRequest>
{
  public LoginValidator()
  {
    RuleFor(x => x.Username).NotEmpty().WithMessage("Kullanıcı adı zorunludur.");
    RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre zorunludur.")
        .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");
  }
}