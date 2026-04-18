using Domain.Categories;
using Domain.Categories.Entities;

namespace Application.UseCases.Categories;

public record CreateCategoryCommand(
    string Name
);

public class CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
{
    public async Task<Guid> Handle(CreateCategoryCommand categoryCommand)
    {
        var category = new Category(categoryCommand.Name);
        await categoryRepository.AddAsync(category);
        await categoryRepository.SaveChangesAsync();

        return category.Id;
    }
}