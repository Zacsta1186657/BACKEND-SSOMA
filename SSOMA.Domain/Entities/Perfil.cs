namespace SSOMA.Domain.Entities;

public class Perfil
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public bool Activo { get; set; } = true;

    // Navigation
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
