using DocsPortal.Core.Models;

namespace DocsPortal.Core.Interfaces;

public interface IPageRepository
{
    Task<DocumentationPage?> GetBySlugAsync(int versionId, string slug);
    Task<DocumentationPage?> GetByIdAsync(int id);
    Task<List<DocumentationPage>> GetByVersionIdAsync(int versionId);
    Task<List<DocumentationPage>> GetRootPagesAsync(int versionId);
    Task<List<DocumentationPage>> GetChildPagesAsync(int parentPageId);
    Task<DocumentationPage?> GetPreviousPageAsync(int versionId, int sortOrder, int? parentPageId);
    Task<DocumentationPage?> GetNextPageAsync(int versionId, int sortOrder, int? parentPageId);
    Task CreateAsync(DocumentationPage page);
    Task UpdateAsync(DocumentationPage page);
    Task DeleteAsync(int id);
    Task<List<DocumentationPage>> SearchAsync(string query, int? productId = null);
    Task<int> GetPageCountAsync(int? productId = null);
    Task<List<DocumentationPage>> GetRecentPagesAsync(int count = 10);
}
