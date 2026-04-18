using Domain;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class BasicRepository<TEntity>
    : IBasicRepository<TEntity> where TEntity : class, IAggregateRoot
{
    private readonly AppDbContext _context;

    public BasicRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TEntity?> FindById(Guid id)
    {
        return await _context.FindAsync<TEntity>(id);
    }

    public async Task AddAsync<TEntity>(TEntity entity)
    {
        await _context.AddAsync(entity);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}