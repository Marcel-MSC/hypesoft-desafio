using FluentValidation;

namespace Hypesoft.Application.UseCases.Products.Commands.CreateProduct;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("O nome do produto é obrigatório.")
            .MaximumLength(100);

        RuleFor(v => v.Price)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.");

        RuleFor(v => v.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");
            
        RuleFor(v => v.CategoryId).NotEmpty();
    }
}