using SSOMA.Application.DTOs;
using SSOMA.Application.Interfaces;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;

namespace SSOMA.Application.Services;

public class PersonaService(IPersonaRepository repo) : IPersonaService
{
    public async Task<IEnumerable<PersonaDto>> GetAllAsync()
    {
        var personas = await repo.GetAllAsync();
        return personas.Select(ToDto);
    }

    public async Task<PersonaDto> GetByIdAsync(int id)
    {
        var persona = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Persona {id} no encontrada");
        return ToDto(persona);
    }

    public async Task<PersonaDto> CreateAsync(CreatePersonaDto dto)
    {
        var existing = await repo.GetByDniAsync(dto.Dni);
        if (existing != null)
            throw new InvalidOperationException($"Ya existe una persona con DNI {dto.Dni}");

        var persona = new Persona
        {
            Nombres = dto.Nombres,
            Apellidos = dto.Apellidos,
            Dni = dto.Dni,
            Email = dto.Email,
            Telefono = dto.Telefono,
            Cargo = dto.Cargo,
        };
        var created = await repo.CreateAsync(persona);

        if (dto.OperacionIds?.Count > 0)
            await repo.UpdateOperacionesAsync(created.Id, dto.OperacionIds);

        return ToDto(await repo.GetByIdAsync(created.Id) ?? created);
    }

    public async Task<PersonaDto> UpdateAsync(int id, UpdatePersonaDto dto)
    {
        var persona = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Persona {id} no encontrada");

        persona.Nombres = dto.Nombres;
        persona.Apellidos = dto.Apellidos;
        persona.Dni = dto.Dni;
        persona.Email = dto.Email;
        persona.Telefono = dto.Telefono;
        persona.Cargo = dto.Cargo;
        persona.Activo = dto.Activo;

        await repo.UpdateAsync(persona);
        await repo.UpdateOperacionesAsync(id, dto.OperacionIds ?? []);

        return ToDto(await repo.GetByIdAsync(id) ?? persona);
    }

    public async Task DeleteAsync(int id)
    {
        _ = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Persona {id} no encontrada");
        await repo.DeleteAsync(id);
    }

    private static PersonaDto ToDto(Persona p) => new(
        p.Id, p.Nombres, p.Apellidos, p.Dni, p.Email, p.Telefono, p.Cargo, p.Activo,
        p.PersonaOperaciones.Select(po => new OperacionSimpleDto(po.Operacion.Id, po.Operacion.Nombre)).ToList()
    );
}
