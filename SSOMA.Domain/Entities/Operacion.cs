namespace SSOMA.Domain.Entities;

public class Operacion
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<PersonaOperacion> PersonaOperaciones { get; set; } = new List<PersonaOperacion>();
}
