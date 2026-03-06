namespace SSOMA.Application.DTOs;

public record OperacionDto(int Id, string Nombre, bool Activo, DateTime FechaCreacion);

public record CreateOperacionDto(string Nombre);

public record UpdateOperacionDto(string Nombre, bool Activo);

/// <summary>Versión compacta para embeber en PersonaDto.</summary>
public record OperacionSimpleDto(int Id, string Nombre);
