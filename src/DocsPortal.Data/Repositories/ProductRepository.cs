using DocsPortal.Core.Interfaces;
using DocsPortal.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DocsPortal.Data.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _db;

    public ProductRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<Product>> GetAllActiveAsync() =>
        await _db.Products.Where(p => p.IsActive).OrderBy(p => p.SortOrder).ThenBy(p => p.Name).ToListAsync();

    public async Task<Product?> GetBySlugAsync(string slug) =>
        await _db.Products.Include(p => p.Versions).FirstOrDefaultAsync(p => p.Slug == slug);

    public async Task<Product?> GetByIdAsync(int id) =>
        await _db.Products.Include(p => p.Versions).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Product>> GetAllAsync() =>
        await _db.Products.OrderBy(p => p.SortOrder).ThenBy(p => p.Name).ToListAsync();

    public async Task CreateAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
    }
}
