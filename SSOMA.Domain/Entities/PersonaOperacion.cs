namespace SSOMA.Domain.Entities;

public class PersonaOperacion
{
    public int PersonaId { get; set; }
    public int OperacionId { get; set; }

    // Navigation
    public Persona Persona { get; set; } = null!;
    public Operacion Operacion { get; set; } = null!;
}
