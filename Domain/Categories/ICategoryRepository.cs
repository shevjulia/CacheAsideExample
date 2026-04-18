using Domain.Categories.Entities;

namespace Domain.Categories;

public interface ICategoryRepository : IBasicRepository<Category>
{
    public Task<List<Category>> GetCategoriesByIds(List<Guid> ids);
    public Task<List<Category>> GetAllAsync();
}