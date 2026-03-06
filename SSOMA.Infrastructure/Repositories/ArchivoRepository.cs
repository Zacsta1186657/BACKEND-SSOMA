using Microsoft.EntityFrameworkCore;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;
using SSOMA.Infrastructure.Data;

namespace SSOMA.Infrastructure.Repositories;

public class ArchivoRepository(AppDbContext db) : IArchivoRepository
{
    public async Task<IEnumerable<ArchivoItem>> GetByParentIdAsync(int? parentId, int usuarioId, bool incluirPrivados) =>
        await db.Archivos
            .Include(a => a.CreadoPor)
            .Where(a => a.ParentId == parentId && (incluirPrivados || a.Visibilidad == "publico"))
            .OrderBy(a => a.Tipo).ThenBy(a => a.Nombre)
            .ToListAsync();

    public async Task<ArchivoItem?> GetByIdAsync(int id) =>
        await db.Archivos.Include(a => a.CreadoPor).FirstOrDefaultAsync(a => a.Id == id);

    public async Task<ArchivoItem> CreateAsync(ArchivoItem item)
    {
        db.Archivos.Add(item);
        await db.SaveChangesAsync();
        return await GetByIdAsync(item.Id) ?? item;
    }

    public async Task DeleteAsync(int id)
    {
        var descendants = await GetDescendantsAsync(id);
        db.Archivos.RemoveRange(descendants);
        var item = await db.Archivos.FindAsync(id);
        if (item != null) db.Archivos.Remove(item);
        await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<ArchivoItem>> GetDescendantsAsync(int parentId)
    {
        var result = new List<ArchivoItem>();
        var children = await db.Archivos.Where(a => a.ParentId == parentId).ToListAsync();
        result.AddRange(children);
        foreach (var child in children.Where(c => c.Tipo == "carpeta"))
            result.AddRange(await GetDescendantsAsync(child.Id));
        return result;
    }
}
