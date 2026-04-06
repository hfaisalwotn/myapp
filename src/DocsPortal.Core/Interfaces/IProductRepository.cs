using DocsPortal.Core.Models;

namespace DocsPortal.Core.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllActiveAsync();
    Task<Product?> GetBySlugAsync(string slug);
    Task<Product?> GetByIdAsync(int id);
    Task<List<Product>> GetAllAsync();
    Task CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}
