using ApiProjectCamp.WebApi.Entities;
using FluentValidation;

namespace ApiProjectCamp.WebApi.ValidationRules
{
    public class ProductValidator : AbstractValidator<Product>
    {
        // FluentValidation metodlarını kullanmak için bir constructor sınıf oluşturuyoruz
        public ProductValidator()
        {
            RuleFor(p => p.ProductName).NotEmpty().WithMessage("Ürün adı boş geçilemez.");
            RuleFor(p => p.ProductName).MinimumLength(2).WithMessage("En az 2 karakter veri girişi yapın.");
            RuleFor(p => p.ProductName).MaximumLength(50).WithMessage("En fazla 50 karakter veri girişi yapın.");


            RuleFor(p => p.Price).NotEmpty().WithMessage("Ürün fiyatı boş geçilemez.").GreaterThan(0).WithMessage("Birim fiyatı sıfırdan büyük olmalıdır.").LessThan(10000).WithMessage("Birim fiyatı 10.000'den küçük olmalıdır.");

            RuleFor(p => p.ProductDescription).NotEmpty().WithMessage("Ürün açıklaması boş geçilemez.");
         }
    }
}
