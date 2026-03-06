using Microsoft.EntityFrameworkCore;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;
using SSOMA.Infrastructure.Data;

namespace SSOMA.Infrastructure.Repositories;

public class OperacionRepository(AppDbContext db) : IOperacionRepository
{
    public async Task<IEnumerable<Operacion>> GetAllAsync() =>
        await db.Operaciones.Where(o => o.Activo).OrderBy(o => o.Nombre).ToListAsync();

    public async Task<Operacion?> GetByIdAsync(int id) =>
        await db.Operaciones.FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Operacion> CreateAsync(Operacion operacion)
    {
        db.Operaciones.Add(operacion);
        await db.SaveChangesAsync();
        return operacion;
    }

    public async Task<Operacion> UpdateAsync(Operacion operacion)
    {
        db.Operaciones.Update(operacion);
        await db.SaveChangesAsync();
        return operacion;
    }

    public async Task DeleteAsync(int id)
    {
        var op = await db.Operaciones.FindAsync(id);
        if (op != null) { op.Activo = false; await db.SaveChangesAsync(); }
    }
}
