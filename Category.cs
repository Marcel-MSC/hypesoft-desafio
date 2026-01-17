using Hypesoft.Domain.Common;

namespace Hypesoft.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    
    // Propriedade de navegação para o EF Core
    public virtual ICollection<Product> Products { get; private set; } = new List<Product>();

    // Construtor vazio para o EF Core
    protected Category() { }

    public Category(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome da categoria é obrigatório.", nameof(name));

        Name = name;
    }

    public void Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome da categoria é obrigatório.", nameof(name));
            
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }
}