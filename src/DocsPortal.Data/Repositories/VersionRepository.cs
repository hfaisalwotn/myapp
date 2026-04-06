using DocsPortal.Core.Interfaces;
using DocsPortal.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DocsPortal.Data.Repositories;

public class VersionRepository : IVersionRepository
{
    private readonly ApplicationDbContext _db;

    public VersionRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<DocumentVersion>> GetByProductIdAsync(int productId) =>
        await _db.DocumentVersions
            .Where(v => v.ProductId == productId)
            .OrderByDescending(v => v.IsLatest)
            .ThenByDescending(v => v.CreatedAt)
            .ToListAsync();

    public async Task<DocumentVersion?> GetBySlugAsync(int productId, string slug) =>
        await _db.DocumentVersions
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.ProductId == productId && v.Slug == slug);

    public async Task<DocumentVersion?> GetLatestAsync(int productId) =>
        await _db.DocumentVersions
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.ProductId == productId && v.IsLatest);

    public async Task<DocumentVersion?> GetByIdAsync(int id) =>
        await _db.DocumentVersions.Include(v => v.Product).FirstOrDefaultAsync(v => v.Id == id);

    public async Task CreateAsync(DocumentVersion version)
    {
        _db.DocumentVersions.Add(version);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(DocumentVersion version)
    {
        _db.DocumentVersions.Update(version);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var version = await _db.DocumentVersions.FindAsync(id);
        if (version != null)
        {
            _db.DocumentVersions.Remove(version);
            await _db.SaveChangesAsync();
        }
    }
}
