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
        return ToDto(await repo.CreateAsync(persona));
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

        return ToDto(await repo.UpdateAsync(persona));
    }

    public async Task DeleteAsync(int id)
    {
        _ = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Persona {id} no encontrada");
        await repo.DeleteAsync(id);
    }

    private static PersonaDto ToDto(Persona p) => new(
        p.Id, p.Nombres, p.Apellidos, p.Dni, p.Email, p.Telefono, p.Cargo, p.Activo
    );
}
