using FluentValidation;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Validators
{
    public class CategoryValidator : AbstractValidator<Category> // Command'leri maplediğimiz için doğrudan Entity'leri validate ediyoruz.
    {
        public CategoryValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Kategori Adı Boş Bırakılamaz.")
                .MinimumLength(3).WithMessage("Kategori adı 3 karakterden az olamaz.")
                .MaximumLength(100).WithMessage("Kategori adı 100 karakteri geçemez.");
        }
    }
}
