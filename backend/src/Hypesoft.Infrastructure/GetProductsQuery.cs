using Hypesoft.Application.UseCases.Products.DTOs;
using MediatR;

namespace Hypesoft.Application.UseCases.Products.Queries.GetProducts;

public record GetProductsQuery : IRequest<IEnumerable<ProductDto>>;