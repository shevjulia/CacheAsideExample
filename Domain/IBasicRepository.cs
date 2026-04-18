namespace Domain;

public interface IBasicRepository<TEntity> where TEntity : class, IAggregateRoot
{
    public Task<TEntity?> FindById(Guid id);
    public Task AddAsync<TEntity>(TEntity entity);
    public Task SaveChangesAsync();
}