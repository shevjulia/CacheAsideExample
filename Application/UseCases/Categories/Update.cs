using System.Text.Json.Serialization;
using Domain.Categories;

namespace Application.UseCases.Categories;

public record UpdateCategoryCommand(
    string Name)
{
    [JsonIgnore]
    public Guid Id { get; set; }
}

public class UpdateCategoryCommandHandler(ICategoryRepository categoryRepository)
{
    public async Task Handle(UpdateCategoryCommand categoryCommand)
    {
        var category = await categoryRepository.FindById(categoryCommand.Id);
        if (category is null)
            throw new Exception("Category not found");

        category.ChangeName(categoryCommand.Name);
        await categoryRepository.SaveChangesAsync();
    }
}