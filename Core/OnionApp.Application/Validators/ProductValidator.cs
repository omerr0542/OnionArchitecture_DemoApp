using FluentValidation;
using OnionApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnionApp.Application.Validators
{
    public class ProductValidator : AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Ürün Adı Boş Bırakılamaz.")
                .MinimumLength(3).WithMessage("Ürün adı 3 karakterden az olamaz.")
                .MaximumLength(200).WithMessage("Ürün adı 200 karakteri geçemez.");

            RuleFor(p => p.Description)
                .NotEmpty().WithMessage("Ürün Açıklaması Boş Bırakılamaz.")
                .MinimumLength(10).WithMessage("Ürün açıklaması 10 karakterden az olamaz.")
                .MaximumLength(1000).WithMessage("Ürün açıklaması 1000 karakteri geçemez.");

            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Ürün Fiyatı 0'dan büyük olmalıdır.");

            RuleFor(p => p.CategoryId)
                .NotEmpty().WithMessage("Kategori ID'si Boş Bırakılamaz.")
                .GreaterThan(0).WithMessage("Geçersiz Kategori ID'si.");
        }
    }
}
