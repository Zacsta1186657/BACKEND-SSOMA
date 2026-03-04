namespace SSOMA.Application.DTOs;

public record LoginRequestDto(string Username, string Password);

public record LoginResponseDto(
    int Id,
    string Username,
    string Perfil,
    string Persona,
    string Token
);
