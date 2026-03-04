namespace SSOMA.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    // FK
    public int PersonaId { get; set; }
    public int PerfilId { get; set; }

    // Navigation
    public Persona Persona { get; set; } = null!;
    public Perfil Perfil { get; set; } = null!;
}
