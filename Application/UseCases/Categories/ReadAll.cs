using Domain.Categories;

namespace Application.UseCases.Categories;

public record GetAllCategoriesQuery();

public class GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository)
{
    public async Task<List<CategoryResponse>> Handle(GetAllCategoriesQuery categoriesQuery)
    {
        var categories = await categoryRepository.GetAllAsync();
        return categories.Select(c => new CategoryResponse(c.Id, c.Name)).ToList();
    }
}