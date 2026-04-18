using Domain.Products.Entities;

namespace Domain.Categories.Entities;

public class Category : IAggregateRoot
{
    public Guid Id { get; init; }
    public string Name { get; private set; }
    public List<Product> Products { get; private set; } = [];

    private Category() { }

    public Category(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }

    public void ChangeName(string name)
    {
        Name = name;
    }
}