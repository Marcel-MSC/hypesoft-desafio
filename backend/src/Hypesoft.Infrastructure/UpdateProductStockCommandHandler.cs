using Hypesoft.Domain.Interfaces;
using MediatR;

namespace Hypesoft.Application.UseCases.Products.Commands.UpdateProductStock;

public class UpdateProductStockCommandHandler : IRequestHandler<UpdateProductStockCommand>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductStockCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task Handle(UpdateProductStockCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            throw new KeyNotFoundException($"Produto com ID {request.Id} não encontrado.");
        }

        product.UpdateStock(request.Quantity);

        await _productRepository.UpdateAsync(product, cancellationToken);
    }
}