using Hypesoft.Domain.Common;

namespace Hypesoft.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    
    public Guid CategoryId { get; private set; }
    public virtual Category? Category { get; private set; }

    protected Product() { }

    public Product(string name, string description, decimal price, int stockQuantity, Guid categoryId)
    {
        ValidateDomain(name, description, price, stockQuantity);
        
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        CategoryId = categoryId;
    }

    public void Update(string name, string description, decimal price, Guid categoryId)
    {
        // Mantém o estoque atual na validação de update geral
        ValidateDomain(name, description, price, StockQuantity);
        
        Name = name;
        Description = description;
        Price = price;
        CategoryId = categoryId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStock(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("A quantidade em estoque não pode ser negativa.", nameof(quantity));
            
        StockQuantity = quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    private void ValidateDomain(string name, string description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome do produto é obrigatório.", nameof(name));
            
        if (price <= 0)
            throw new ArgumentException("O preço deve ser maior que zero.", nameof(price));
            
        if (stockQuantity < 0)
            throw new ArgumentException("A quantidade em estoque não pode ser negativa.", nameof(stockQuantity));
    }
}