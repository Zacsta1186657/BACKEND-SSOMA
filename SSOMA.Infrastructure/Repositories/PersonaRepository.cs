using Microsoft.EntityFrameworkCore;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;
using SSOMA.Infrastructure.Data;

namespace SSOMA.Infrastructure.Repositories;

public class PersonaRepository(AppDbContext db) : IPersonaRepository
{
    public async Task<IEnumerable<Persona>> GetAllAsync() =>
        await db.Personas.Where(p => p.Activo).OrderBy(p => p.Apellidos).ToListAsync();

    public async Task<Persona?> GetByIdAsync(int id) =>
        await db.Personas.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Persona?> GetByDniAsync(string dni) =>
        await db.Personas.FirstOrDefaultAsync(p => p.Dni == dni);

    public async Task<Persona> CreateAsync(Persona persona)
    {
        db.Personas.Add(persona);
        await db.SaveChangesAsync();
        return persona;
    }

    public async Task<Persona> UpdateAsync(Persona persona)
    {
        db.Personas.Update(persona);
        await db.SaveChangesAsync();
        return persona;
    }

    public async Task DeleteAsync(int id)
    {
        var persona = await db.Personas.FindAsync(id);
        if (persona != null)
        {
            persona.Activo = false;
            await db.SaveChangesAsync();
        }
    }
}
