using Domain.Categories.Entities;

namespace Domain.Products.Entities;

public class Product : IAggregateRoot
{
    public Guid Id { get; init; }
    public Sku Sku { get; init; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public List<Category> Categories { get; private set; } = [];

    private Product() { }

    public Product(Sku sku, string name, decimal price)
    {
        Id = Guid.NewGuid();
        Sku = sku;
        Name = name;
        Price = price;
    }

    public void Update(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public void AssignCategory(Category category)
    {
        Categories.Add(category);
    }

    public void UnAssignCategories(Category category)
    {
        Categories.Remove(category);
    }
}