using DocsPortal.Core.Models;

namespace DocsPortal.Core.Interfaces;

public interface IVersionRepository
{
    Task<List<DocumentVersion>> GetByProductIdAsync(int productId);
    Task<DocumentVersion?> GetBySlugAsync(int productId, string slug);
    Task<DocumentVersion?> GetLatestAsync(int productId);
    Task<DocumentVersion?> GetByIdAsync(int id);
    Task CreateAsync(DocumentVersion version);
    Task UpdateAsync(DocumentVersion version);
    Task DeleteAsync(int id);
}
