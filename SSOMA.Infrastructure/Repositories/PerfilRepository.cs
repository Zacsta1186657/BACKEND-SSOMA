using Microsoft.EntityFrameworkCore;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;
using SSOMA.Infrastructure.Data;

namespace SSOMA.Infrastructure.Repositories;

public class PerfilRepository(AppDbContext db) : IPerfilRepository
{
    public async Task<IEnumerable<Perfil>> GetAllAsync() =>
        await db.Perfiles.Where(p => p.Activo).OrderBy(p => p.Nombre).ToListAsync();

    public async Task<Perfil?> GetByIdAsync(int id) =>
        await db.Perfiles.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Perfil> CreateAsync(Perfil perfil)
    {
        db.Perfiles.Add(perfil);
        await db.SaveChangesAsync();
        return perfil;
    }

    public async Task<Perfil> UpdateAsync(Perfil perfil)
    {
        db.Perfiles.Update(perfil);
        await db.SaveChangesAsync();
        return perfil;
    }

    public async Task DeleteAsync(int id)
    {
        var perfil = await db.Perfiles.FindAsync(id);
        if (perfil != null) { perfil.Activo = false; await db.SaveChangesAsync(); }
    }
}
