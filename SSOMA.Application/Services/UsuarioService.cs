using SSOMA.Application.DTOs;
using SSOMA.Application.Interfaces;
using SSOMA.Domain.Entities;
using SSOMA.Domain.Interfaces;
using BCrypt.Net;

namespace SSOMA.Application.Services;

public class UsuarioService(
    IUsuarioRepository usuarioRepo,
    IPersonaRepository personaRepo,
    IPerfilRepository perfilRepo
) : IUsuarioService
{
    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        var usuarios = await usuarioRepo.GetAllAsync();
        return usuarios.Select(ToDto);
    }

    public async Task<UsuarioDto> GetByIdAsync(int id)
    {
        var usuario = await usuarioRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario {id} no encontrado");
        return ToDto(usuario);
    }

    public async Task<UsuarioDto> CreateAsync(CreateUsuarioDto dto)
    {
        var existing = await usuarioRepo.GetByUsernameAsync(dto.Username);
        if (existing != null)
            throw new InvalidOperationException($"El username '{dto.Username}' ya está en uso");

        _ = await personaRepo.GetByIdAsync(dto.PersonaId)
            ?? throw new KeyNotFoundException($"Persona {dto.PersonaId} no encontrada");
        _ = await perfilRepo.GetByIdAsync(dto.PerfilId)
            ?? throw new KeyNotFoundException($"Perfil {dto.PerfilId} no encontrado");

        var usuario = new Usuario
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            PersonaId = dto.PersonaId,
            PerfilId = dto.PerfilId,
        };
        return ToDto(await usuarioRepo.CreateAsync(usuario));
    }

    public async Task<UsuarioDto> UpdateAsync(int id, UpdateUsuarioDto dto)
    {
        var usuario = await usuarioRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario {id} no encontrado");

        var existing = await usuarioRepo.GetByUsernameAsync(dto.Username);
        if (existing != null && existing.Id != id)
            throw new InvalidOperationException($"El username '{dto.Username}' ya está en uso");

        usuario.Username = dto.Username;
        if (!string.IsNullOrEmpty(dto.Password))
            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        usuario.PersonaId = dto.PersonaId;
        usuario.PerfilId = dto.PerfilId;
        usuario.Activo = dto.Activo;

        return ToDto(await usuarioRepo.UpdateAsync(usuario));
    }

    public async Task DeleteAsync(int id)
    {
        _ = await usuarioRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario {id} no encontrado");
        await usuarioRepo.DeleteAsync(id);
    }

    private static UsuarioDto ToDto(Usuario u) => new(
        u.Id, u.Username, u.PersonaId, u.PerfilId,
        new PersonaSimpleDto(u.Persona.Id, u.Persona.Nombres, u.Persona.Apellidos, u.Persona.Dni, u.Persona.Email, u.Persona.Telefono, u.Persona.Cargo, u.Persona.Activo),
        new PerfilDto(u.Perfil.Id, u.Perfil.Nombre, u.Perfil.Descripcion, u.Perfil.Activo, System.Text.Json.JsonSerializer.Deserialize<List<string>>(u.Perfil.ModulosJson) ?? [], u.Perfil.PaginaInicio),
        u.Activo, u.FechaCreacion
    );
}
