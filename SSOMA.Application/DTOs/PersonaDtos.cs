namespace SSOMA.Application.DTOs;

public record PersonaDto(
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
    string? Cargo
);

public record UpdatePersonaDto(
    string Nombres,
    string Apellidos,
    string Dni,
    string Email,
    string? Telefono,
    string? Cargo,
    bool Activo
);
