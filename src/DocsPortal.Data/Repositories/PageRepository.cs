using DocsPortal.Core.Interfaces;
using DocsPortal.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DocsPortal.Data.Repositories;

public class PageRepository : IPageRepository
{
    private readonly ApplicationDbContext _db;

    public PageRepository(ApplicationDbContext db) => _db = db;

    public async Task<DocumentationPage?> GetBySlugAsync(int versionId, string slug) =>
        await _db.DocumentationPages
            .Include(p => p.Version).ThenInclude(v => v.Product)
            .Include(p => p.ParentPage)
            .Include(p => p.ChildPages.OrderBy(c => c.SortOrder))
            .FirstOrDefaultAsync(p => p.VersionId == versionId && p.Slug == slug && p.IsPublished);

    public async Task<DocumentationPage?> GetByIdAsync(int id) =>
        await _db.DocumentationPages
            .Include(p => p.Version).ThenInclude(v => v.Product)
            .Include(p => p.ParentPage)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<DocumentationPage>> GetByVersionIdAsync(int versionId) =>
        await _db.DocumentationPages
            .Where(p => p.VersionId == versionId && p.IsPublished)
            .OrderBy(p => p.SortOrder)
            .ToListAsync();

    public async Task<List<DocumentationPage>> GetRootPagesAsync(int versionId) =>
        await _db.DocumentationPages
            .Where(p => p.VersionId == versionId && p.ParentPageId == null && p.IsPublished)
            .Include(p => p.ChildPages.Where(c => c.IsPublished).OrderBy(c => c.SortOrder))
            .OrderBy(p => p.SortOrder)
            .ToListAsync();

    public async Task<List<DocumentationPage>> GetChildPagesAsync(int parentPageId) =>
        await _db.DocumentationPages
            .Where(p => p.ParentPageId == parentPageId && p.IsPublished)
            .OrderBy(p => p.SortOrder)
            .ToListAsync();

    public async Task<DocumentationPage?> GetPreviousPageAsync(int versionId, int sortOrder, int? parentPageId) =>
        await _db.DocumentationPages
            .Where(p => p.VersionId == versionId && p.IsPublished && p.SortOrder < sortOrder && p.ParentPageId == parentPageId)
            .OrderByDescending(p => p.SortOrder)
            .FirstOrDefaultAsync();

    public async Task<DocumentationPage?> GetNextPageAsync(int versionId, int sortOrder, int? parentPageId) =>
        await _db.DocumentationPages
            .Where(p => p.VersionId == versionId && p.IsPublished && p.SortOrder > sortOrder && p.ParentPageId == parentPageId)
            .OrderBy(p => p.SortOrder)
            .FirstOrDefaultAsync();

    public async Task CreateAsync(DocumentationPage page)
    {
        _db.DocumentationPages.Add(page);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(DocumentationPage page)
    {
        page.UpdatedAt = DateTime.UtcNow;
        _db.DocumentationPages.Update(page);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var page = await _db.DocumentationPages.FindAsync(id);
        if (page != null)
        {
            _db.DocumentationPages.Remove(page);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<List<DocumentationPage>> SearchAsync(string query, int? productId = null)
    {
        var q = _db.DocumentationPages
            .Include(p => p.Version).ThenInclude(v => v.Product)
            .Where(p => p.IsPublished &&
                (p.Title.Contains(query) || (p.MarkdownContent != null && p.MarkdownContent.Contains(query))));

        if (productId.HasValue)
            q = q.Where(p => p.Version.ProductId == productId.Value);

        return await q.OrderBy(p => p.Title).Take(50).ToListAsync();
    }

    public async Task<int> GetPageCountAsync(int? productId = null)
    {
        var q = _db.DocumentationPages.AsQueryable();
        if (productId.HasValue)
            q = q.Where(p => p.Version.ProductId == productId.Value);
        return await q.CountAsync();
    }

    public async Task<List<DocumentationPage>> GetRecentPagesAsync(int count = 10) =>
        await _db.DocumentationPages
            .Include(p => p.Version).ThenInclude(v => v.Product)
            .OrderByDescending(p => p.UpdatedAt ?? p.CreatedAt)
            .Take(count)
            .ToListAsync();
}
