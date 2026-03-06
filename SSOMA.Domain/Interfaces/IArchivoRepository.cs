using SSOMA.Domain.Entities;

namespace SSOMA.Domain.Interfaces;

public interface IArchivoRepository
{
    Task<IEnumerable<ArchivoItem>> GetByParentIdAsync(int? parentId, int usuarioId, bool incluirPrivados);
    Task<ArchivoItem?> GetByIdAsync(int id);
    Task<ArchivoItem> CreateAsync(ArchivoItem item);
    Task DeleteAsync(int id);
    Task<IEnumerable<ArchivoItem>> GetDescendantsAsync(int parentId);
}
