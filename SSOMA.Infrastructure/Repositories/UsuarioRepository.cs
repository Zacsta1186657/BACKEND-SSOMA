using Microsoft.EntityFrameworkCore;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;
using SSOMA.Infrastructure.Data;

namespace SSOMA.Infrastructure.Repositories;

public class UsuarioRepository(AppDbContext db) : IUsuarioRepository
{
    public async Task<IEnumerable<Usuario>> GetAllAsync() =>
        await db.Usuarios
            .Include(u => u.Persona)
            .Include(u => u.Perfil)
            .OrderBy(u => u.Username)
            .ToListAsync();

    public async Task<Usuario?> GetByIdAsync(int id) =>
        await db.Usuarios
            .Include(u => u.Persona)
            .Include(u => u.Perfil)
            .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<Usuario?> GetByUsernameAsync(string username) =>
        await db.Usuarios
            .Include(u => u.Persona)
            .Include(u => u.Perfil)
            .FirstOrDefaultAsync(u => u.Username == username);

    public async Task<Usuario> CreateAsync(Usuario usuario)
    {
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return await GetByIdAsync(usuario.Id) ?? usuario;
    }

    public async Task<Usuario> UpdateAsync(Usuario usuario)
    {
        db.Usuarios.Update(usuario);
        await db.SaveChangesAsync();
        return await GetByIdAsync(usuario.Id) ?? usuario;
    }

    public async Task DeleteAsync(int id)
    {
        var u = await db.Usuarios.FindAsync(id);
        if (u != null) { db.Usuarios.Remove(u); await db.SaveChangesAsync(); }
    }
}
