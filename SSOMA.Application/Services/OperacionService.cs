using SSOMA.Application.DTOs;
using SSOMA.Application.Interfaces;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;

namespace SSOMA.Application.Services;

public class OperacionService(IOperacionRepository repo) : IOperacionService
{
    public async Task<IEnumerable<OperacionDto>> GetAllAsync()
    {
        var ops = await repo.GetAllAsync();
        return ops.Select(ToDto);
    }

    public async Task<OperacionDto> GetByIdAsync(int id)
    {
        var op = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Operación {id} no encontrada");
        return ToDto(op);
    }

    public async Task<OperacionDto> CreateAsync(CreateOperacionDto dto)
    {
        var op = new Operacion { Nombre = dto.Nombre.Trim() };
        return ToDto(await repo.CreateAsync(op));
    }

    public async Task<OperacionDto> UpdateAsync(int id, UpdateOperacionDto dto)
    {
        var op = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Operación {id} no encontrada");
        op.Nombre = dto.Nombre.Trim();
        op.Activo = dto.Activo;
        return ToDto(await repo.UpdateAsync(op));
    }

    public async Task DeleteAsync(int id)
    {
        _ = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Operación {id} no encontrada");
        await repo.DeleteAsync(id);
    }

    private static OperacionDto ToDto(Operacion o) => new(o.Id, o.Nombre, o.Activo, o.FechaCreacion);
}
