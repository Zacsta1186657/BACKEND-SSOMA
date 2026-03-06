namespace SSOMA.Domain.Entities;

public class ArchivoItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty; // "carpeta" | "archivo"
    public string? Extension { get; set; }
    public long? Tamanio { get; set; }
    public string? RutaFisica { get; set; }
    public string Visibilidad { get; set; } = "publico"; // "publico" | "privado"
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaModificacion { get; set; } = DateTime.UtcNow;

    // FK
    public int? ParentId { get; set; }
    public int CreadoPorId { get; set; }

    // Navigation
    public ArchivoItem? Parent { get; set; }
    public ICollection<ArchivoItem> Children { get; set; } = new List<ArchivoItem>();
    public Usuario CreadoPor { get; set; } = null!;
}
