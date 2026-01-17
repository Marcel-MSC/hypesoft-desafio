using MediatR;

namespace Hypesoft.Application.UseCases.Products.Commands.UpdateProductStock;

public record UpdateProductStockCommand(Guid Id, int Quantity) : IRequest;