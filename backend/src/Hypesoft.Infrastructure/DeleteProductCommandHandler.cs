using Hypesoft.Domain.Interfaces;
using MediatR;

namespace Hypesoft.Application.UseCases.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand>
{
    private readonly IProductRepository _productRepository;

    public DeleteProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            throw new KeyNotFoundException($"Produto com ID {request.Id} não encontrado.");
        }

        await _productRepository.DeleteAsync(product, cancellationToken);
    }
}