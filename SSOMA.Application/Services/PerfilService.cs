using System.Text.Json;
using SSOMA.Application.DTOs;
using SSOMA.Application.Interfaces;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;

namespace SSOMA.Application.Services;

public class PerfilService(IPerfilRepository repo) : IPerfilService
{
    public async Task<IEnumerable<PerfilDto>> GetAllAsync()
    {
        var perfiles = await repo.GetAllAsync();
        return perfiles.Select(ToDto);
    }

    public async Task<PerfilDto> GetByIdAsync(int id)
    {
        var perfil = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Perfil {id} no encontrado");
        return ToDto(perfil);
    }

    public async Task<PerfilDto> CreateAsync(CreatePerfilDto dto)
    {
        var perfil = new Perfil { Nombre = dto.Nombre.ToUpper(), Descripcion = dto.Descripcion };
        return ToDto(await repo.CreateAsync(perfil));
    }

    public async Task<PerfilDto> UpdateAsync(int id, UpdatePerfilDto dto)
    {
        var perfil = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Perfil {id} no encontrado");
        perfil.Nombre = dto.Nombre.ToUpper();
        perfil.Descripcion = dto.Descripcion;
        perfil.Activo = dto.Activo;
        return ToDto(await repo.UpdateAsync(perfil));
    }

    public async Task DeleteAsync(int id)
    {
        _ = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Perfil {id} no encontrado");
        await repo.DeleteAsync(id);
    }

    public async Task<PerfilDto> SetModulosAsync(int id, SetModulosDto dto)
    {
        var perfil = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Perfil {id} no encontrado");
        perfil.ModulosJson = JsonSerializer.Serialize(dto.Modulos);
        perfil.PaginaInicio = dto.PaginaInicio;
        return ToDto(await repo.UpdateAsync(perfil));
    }

    private static PerfilDto ToDto(Perfil p) => new(
        p.Id,
        p.Nombre,
        p.Descripcion,
        p.Activo,
        JsonSerializer.Deserialize<List<string>>(p.ModulosJson) ?? [],
        p.PaginaInicio
    );
}
