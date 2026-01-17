using MediatR;

namespace Hypesoft.Application.UseCases.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(string Name) : IRequest<Guid>;