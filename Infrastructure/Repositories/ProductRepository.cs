using Domain.Products;
using Domain.Products.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository : BasicRepository<Product>, IProductRepository
{
    private AppDbContext _context;
    private DbSet<Product> _products;

    public ProductRepository(AppDbContext dbContext) : base(dbContext)
    {
        _context = dbContext;
        _products = _context.Products;
    }
}