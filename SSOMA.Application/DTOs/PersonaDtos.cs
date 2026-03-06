namespace SSOMA.Application.DTOs;

public record PersonaDto(
    int Id,
    string Nombres,
    string Apellidos,
    string Dni,
    string Email,
    string? Telefono,
    string? Cargo,
    bool Activo,
    List<OperacionSimpleDto> Operaciones
);

/// <summary>Versión sin operaciones, para embeber en UsuarioDto.</summary>
public record PersonaSimpleDto(
    int Id,
    string Nombres,
    string Apellidos,
    string Dni,
    string Email,
    string? Telefono,
    string? Cargo,
    bool Activo
);

public record CreatePersonaDto(
    string Nombres,
    string Apellidos,
    string Dni,
    string Email,
    string? Telefono,
    string? Cargo,
    List<int>? OperacionIds
);

public record UpdatePersonaDto(
    string Nombres,
    string Apellidos,
    string Dni,
    string Email,
    string? Telefono,
    string? Cargo,
    bool Activo,
    List<int>? OperacionIds
);
