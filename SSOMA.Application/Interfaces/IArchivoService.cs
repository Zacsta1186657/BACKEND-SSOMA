using SSOMA.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace SSOMA.Application.Interfaces;

public interface IArchivoService
{
    Task<IEnumerable<ArchivoItemDto>> GetByParentIdAsync(int? parentId, int usuarioId, bool incluirPrivados);
    Task<ArchivoItemDto> CreateCarpetaAsync(CreateCarpetaDto dto, int usuarioId, bool puedePrivado);
    Task<ArchivoItemDto> UploadArchivoAsync(IFormFile file, int? parentId, string? visibilidad, int usuarioId, bool puedePrivado);
    Task DeleteAsync(int id);
    Task<(string path, string nombre, string? extension)> GetFileForDownloadAsync(int id);
}
