using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SSOMA.Application.DTOs;
using SSOMA.Application.Interfaces;
using SSOMA.Domain.Interfaces;

namespace SSOMA.Application.Services;

public class AuthService(IUsuarioRepository repo, IConfiguration config) : IAuthService
{
    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var usuario = await repo.GetByUsernameAsync(dto.Username)
            ?? throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");

        if (!usuario.Activo)
            throw new UnauthorizedAccessException("Usuario inactivo");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
            throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");

        var token = GenerateToken(usuario.Id, usuario.Username, usuario.Perfil.Nombre);
        var modulos = JsonSerializer.Deserialize<List<string>>(usuario.Perfil.ModulosJson) ?? [];

        return new LoginResponseDto(
            usuario.Id,
            usuario.Username,
            usuario.Perfil.Nombre,
            $"{usuario.Persona.Nombres} {usuario.Persona.Apellidos}",
            token,
            modulos,
            usuario.Perfil.PaginaInicio
        );
    }

    private string GenerateToken(int id, string username, string perfil)
    {
        var jwtKey = config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, perfil),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
