using MediatR;

namespace Hypesoft.Application.UseCases.Products.Commands.DeleteProduct;

public record DeleteProductCommand(Guid Id) : IRequest;