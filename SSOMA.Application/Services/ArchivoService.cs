using Microsoft.AspNetCore.Http;
using SSOMA.Application.DTOs;
using SSOMA.Application.Interfaces;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;

namespace SSOMA.Application.Services;

public class ArchivoService(IArchivoRepository repo, IUsuarioRepository usuarioRepo) : IArchivoService
{
    public async Task<IEnumerable<ArchivoItemDto>> GetByParentIdAsync(int? parentId, int usuarioId, bool incluirPrivados)
    {
        var items = await repo.GetByParentIdAsync(parentId, usuarioId, incluirPrivados);
        return items.Select(ToDto);
    }

    public async Task<ArchivoItemDto> CreateCarpetaAsync(CreateCarpetaDto dto, int usuarioId, bool puedePrivado)
    {
        var visibilidad = puedePrivado && dto.Visibilidad == "privado" ? "privado" : "publico";
        var item = new ArchivoItem
        {
            Nombre = dto.Nombre,
            Tipo = "carpeta",
            Visibilidad = visibilidad,
            ParentId = dto.ParentId,
            CreadoPorId = usuarioId,
        };
        return ToDto(await repo.CreateAsync(item));
    }

    public async Task<ArchivoItemDto> UploadArchivoAsync(IFormFile file, int? parentId, string? visibilidad, int usuarioId, bool puedePrivado)
    {
        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using (var stream = File.Create(filePath))
            await file.CopyToAsync(stream);

        var ext = Path.GetExtension(file.FileName).TrimStart('.');
        var vis = puedePrivado && visibilidad == "privado" ? "privado" : "publico";

        var item = new ArchivoItem
        {
            Nombre = file.FileName,
            Tipo = "archivo",
            Extension = ext,
            Tamanio = file.Length,
            RutaFisica = filePath,
            Visibilidad = vis,
            ParentId = parentId,
            CreadoPorId = usuarioId,
        };
        return ToDto(await repo.CreateAsync(item));
    }

    public async Task DeleteAsync(int id)
    {
        var item = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Archivo {id} no encontrado");

        if (item.Tipo == "archivo" && item.RutaFisica != null && File.Exists(item.RutaFisica))
            File.Delete(item.RutaFisica);

        var descendants = await repo.GetDescendantsAsync(id);
        foreach (var d in descendants)
        {
            if (d.RutaFisica != null && File.Exists(d.RutaFisica))
                File.Delete(d.RutaFisica);
        }

        await repo.DeleteAsync(id);
    }

    public async Task<(string path, string nombre, string? extension)> GetFileForDownloadAsync(int id)
    {
        var item = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Archivo {id} no encontrado");

        if (item.Tipo != "archivo" || item.RutaFisica == null)
            throw new InvalidOperationException("El elemento no es un archivo descargable");

        if (!File.Exists(item.RutaFisica))
            throw new FileNotFoundException("El archivo físico no existe en el servidor");

        return (item.RutaFisica, item.Nombre, item.Extension);
    }

    private static ArchivoItemDto ToDto(ArchivoItem i) => new(
        i.Id, i.Nombre, i.Tipo, i.Extension, i.Tamanio,
        i.FechaCreacion, i.FechaModificacion, i.ParentId,
        i.CreadoPor?.Username ?? "sistema", i.Visibilidad
    );
}
