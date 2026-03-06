namespace SSOMA.Application.DTOs;

public record PerfilDto(
    int Id,
    string Nombre,
    string? Descripcion,
    bool Activo,
    List<string> Modulos,
    string PaginaInicio
);

public record CreatePerfilDto(string Nombre, string? Descripcion);

public record UpdatePerfilDto(string Nombre, string? Descripcion, bool Activo);

/// <summary>Payload para configurar los módulos y página de inicio de un perfil.</summary>
public record SetModulosDto(List<string> Modulos, string PaginaInicio);
