namespace SSOMA.Domain.Entities;

public class Perfil
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public bool Activo { get; set; } = true;

    /// <summary>Claves de módulos permitidos, almacenadas como JSON. Ej: ["dashboard","archivos"]</summary>
    public string ModulosJson { get; set; } = "[]";

    /// <summary>Ruta a la que se redirige tras el login. Ej: "/dashboard"</summary>
    public string PaginaInicio { get; set; } = "/dashboard";

    // Navigation
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
