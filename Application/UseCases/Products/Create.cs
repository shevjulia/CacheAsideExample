using Domain.Categories;
using Domain.Categories.Entities;
using Domain.Products;
using Domain.Products.Entities;

namespace Application.UseCases.Products;

public record CreateCommand(
    string Name,
    string Sku,
    decimal Price,
    List<Guid> CategoryIds
);

public class CreateCommandHandler(IProductRepository productRepository, ICategoryRepository categoryRepository)
{
    public async Task<Guid> Handle(CreateCommand command)
    {
        List<Category> categories = await categoryRepository.GetCategoriesByIds(command.CategoryIds);
        var product = new Product(
            new Sku(command.Sku),
            command.Name,
            command.Price);

        categories.ForEach(product.AssignCategory);

        await productRepository.AddAsync(product);
        await productRepository.SaveChangesAsync();

        return product.Id;
    }
}