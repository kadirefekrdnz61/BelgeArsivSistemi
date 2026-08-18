using FluentValidation;
using Proje.DTOs;

namespace Proje.Validators
{
    public class KullaniciCreateDtoValidator : AbstractValidator<KullaniciCreateDto>
    {
        public KullaniciCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad Soyad alanı boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Ad Soyad en az 3 karakter olmalıdır.");

            RuleFor(x => x.Eposta)
                .NotEmpty().WithMessage("E-Posta alanı boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir E-Posta adresi giriniz.");

            RuleFor(x => x.Sifre)
                .NotEmpty().WithMessage("Şifre boş bırakılamaz.")
                .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");

            RuleFor(x => x.BirimId)
                .GreaterThan(0).WithMessage("Lütfen geçerli bir birim seçiniz.");

            RuleFor(x => x.RolId)
                .GreaterThan(0).WithMessage("Lütfen geçerli bir rol seçiniz.");
        }
    }
}