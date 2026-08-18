using FluentValidation;
using Proje.DTOs;


namespace Proje.Validators
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator() { 
        RuleFor(x => x.Eposta)
                .NotEmpty().WithMessage("Eposta alanı boş olamaz.")
                .EmailAddress().WithMessage("Geçerli bir E-Posta adresi giriniz.");

        RuleFor(x => x.Parola)
                    .NotEmpty().WithMessage("Şifre alanı boş olamaz.");


        }
    }
}
