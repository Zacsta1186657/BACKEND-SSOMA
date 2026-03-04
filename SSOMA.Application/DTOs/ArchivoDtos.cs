using Microsoft.AspNetCore.Http;

namespace SSOMA.Application.DTOs;

public record ArchivoItemDto(
    int Id,
    string Nombre,
    string Tipo,
    string? Extension,
    long? Tamanio,
    DateTime FechaCreacion,
    DateTime FechaModificacion,
    int? ParentId,
    string CreadoPor
);

public record CreateCarpetaDto(string Nombre, int? ParentId);

public class UploadArchivoRequest
{
    public IFormFile File { get; set; } = null!;
    public int? ParentId { get; set; }
}
