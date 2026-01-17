using Hypesoft.Application.UseCases.Products.DTOs;
using MediatR;

namespace Hypesoft.Application.UseCases.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;