using MediatR;

namespace Hypesoft.Application.UseCases.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<IEnumerable<CategoryDto>>;