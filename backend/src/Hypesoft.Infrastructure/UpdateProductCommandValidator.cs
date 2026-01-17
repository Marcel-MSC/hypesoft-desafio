using FluentValidation;

namespace Hypesoft.Application.UseCases.Products.Commands.UpdateProduct;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(v => v.Id).NotEmpty();
        
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("O nome do produto é obrigatório.");

        RuleFor(v => v.Price)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.");
    }
}