namespace Hypesoft.Application.UseCases.Products.DTOs;

public record ProductDto(Guid Id, string Name, string Description, decimal Price, int StockQuantity, Guid CategoryId, string? CategoryName);