using Domain.Categories;
using Domain.Categories.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository : BasicRepository<Category>, ICategoryRepository
{
    private AppDbContext _context;
    private DbSet<Category> _categories;

    public CategoryRepository(AppDbContext context) : base(context)
    {
        _context = context;
        _categories = context.Categories;
    }

    public async Task<List<Category>> GetCategoriesByIds(List<Guid> ids)
    {
        return await _categories.Where(c => ids.Contains(c.Id)).ToListAsync();
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _categories.ToListAsync();
    }
}