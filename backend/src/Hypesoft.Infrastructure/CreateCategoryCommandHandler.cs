using Hypesoft.Domain.Entities;
using Hypesoft.Domain.Interfaces;
using MediatR;

namespace Hypesoft.Application.UseCases.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
{
    private readonly ICategoryRepository _categoryRepository;

    public CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category(request.Name);

        await _categoryRepository.AddAsync(category, cancellationToken);

        return category.Id;
    }
}