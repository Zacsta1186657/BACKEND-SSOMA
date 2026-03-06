namespace SSOMA.Domain.Entities;

public class Persona
{
    public int Id { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Cargo { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public bool Activo { get; set; } = true;

    // Navigation
    public Usuario? Usuario { get; set; }
    public ICollection<PersonaOperacion> PersonaOperaciones { get; set; } = new List<PersonaOperacion>();
}
