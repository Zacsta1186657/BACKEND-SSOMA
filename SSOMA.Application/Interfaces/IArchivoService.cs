using SSOMA.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace SSOMA.Application.Interfaces;

public interface IArchivoService
{
    Task<IEnumerable<ArchivoItemDto>> GetByParentIdAsync(int? parentId, int usuarioId);
    Task<ArchivoItemDto> CreateCarpetaAsync(CreateCarpetaDto dto, int usuarioId);
    Task<ArchivoItemDto> UploadArchivoAsync(IFormFile file, int? parentId, int usuarioId);
    Task DeleteAsync(int id);
}
