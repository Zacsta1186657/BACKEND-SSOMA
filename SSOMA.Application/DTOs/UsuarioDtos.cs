namespace SSOMA.Application.DTOs;

public record UsuarioDto(
    int Id,
    string Username,
    int PersonaId,
    int PerfilId,
    PersonaSimpleDto Persona,
    PerfilDto Perfil,
    bool Activo,
    DateTime FechaCreacion
);

public record CreateUsuarioDto(
    string Username,
    string Password,
    int PersonaId,
    int PerfilId
);

public record UpdateUsuarioDto(
    string Username,
    string? Password,
    int PersonaId,
    int PerfilId,
    bool Activo
);
