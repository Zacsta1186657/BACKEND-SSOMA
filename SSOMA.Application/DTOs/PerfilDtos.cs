namespace SSOMA.Application.DTOs;

public record PerfilDto(int Id, string Nombre, string? Descripcion, bool Activo);

public record CreatePerfilDto(string Nombre, string? Descripcion);

public record UpdatePerfilDto(string Nombre, string? Descripcion, bool Activo);
