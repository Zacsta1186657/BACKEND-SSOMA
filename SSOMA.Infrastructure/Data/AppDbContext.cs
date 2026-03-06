using Microsoft.EntityFrameworkCore;
using SSOMA.Domain.Entities;

namespace SSOMA.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Perfil> Perfiles => Set<Perfil>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<ArchivoItem> Archivos => Set<ArchivoItem>();
    public DbSet<Operacion> Operaciones => Set<Operacion>();
    public DbSet<PersonaOperacion> PersonaOperaciones => Set<PersonaOperacion>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Persona>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombres).HasMaxLength(100).IsRequired();
            e.Property(x => x.Apellidos).HasMaxLength(100).IsRequired();
            e.Property(x => x.Dni).HasMaxLength(8).IsRequired();
            e.HasIndex(x => x.Dni).IsUnique();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.Telefono).HasMaxLength(20);
            e.Property(x => x.Cargo).HasMaxLength(100);
        });

        mb.Entity<Perfil>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Nombre).IsUnique();
            e.Property(x => x.Descripcion).HasMaxLength(200);
            e.Property(x => x.ModulosJson).HasMaxLength(2000).HasDefaultValue("[]").IsRequired();
            e.Property(x => x.PaginaInicio).HasMaxLength(100).HasDefaultValue("/dashboard").IsRequired();
        });

        mb.Entity<Usuario>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Username).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired();
            e.HasOne(x => x.Persona).WithOne(x => x.Usuario)
                .HasForeignKey<Usuario>(x => x.PersonaId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Perfil).WithMany(x => x.Usuarios)
                .HasForeignKey(x => x.PerfilId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<ArchivoItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(255).IsRequired();
            e.Property(x => x.Tipo).HasMaxLength(10).IsRequired();
            e.Property(x => x.Extension).HasMaxLength(20);
            e.Property(x => x.RutaFisica).HasMaxLength(500);
            e.Property(x => x.Visibilidad).HasMaxLength(10).HasDefaultValue("publico").IsRequired();
            e.HasOne(x => x.Parent).WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.CreadoPor).WithMany()
                .HasForeignKey(x => x.CreadoPorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Operacion>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        mb.Entity<PersonaOperacion>(e =>
        {
            e.HasKey(x => new { x.PersonaId, x.OperacionId });
            e.HasOne(x => x.Persona).WithMany(x => x.PersonaOperaciones)
                .HasForeignKey(x => x.PersonaId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Operacion).WithMany(x => x.PersonaOperaciones)
                .HasForeignKey(x => x.OperacionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Seed data ──────────────────────────────────────────────
        mb.Entity<Perfil>().HasData(
            new Perfil
            {
                Id = 1, Nombre = "ADMIN", Descripcion = "Administrador del sistema",
                FechaCreacion = new DateTime(2026, 1, 1),
                ModulosJson = "[\"dashboard\",\"archivos\",\"admin\",\"admin.usuarios\",\"admin.perfiles\",\"admin.personas\",\"operaciones\"]",
                PaginaInicio = "/dashboard"
            },
            new Perfil
            {
                Id = 2, Nombre = "SUPERVISOR", Descripcion = "Supervisión de documentos",
                FechaCreacion = new DateTime(2026, 1, 1),
                ModulosJson = "[\"dashboard\",\"archivos\"]",
                PaginaInicio = "/dashboard"
            },
            new Perfil
            {
                Id = 3, Nombre = "OPERARIO", Descripcion = "Acceso básico",
                FechaCreacion = new DateTime(2026, 1, 1),
                ModulosJson = "[\"dashboard\",\"archivos\"]",
                PaginaInicio = "/archivos"
            }
        );

        mb.Entity<Persona>().HasData(
            new Persona { Id = 1, Nombres = "Administrador", Apellidos = "del Sistema", Dni = "00000001", Email = "admin@ssoma.com", Cargo = "Administrador", FechaCreacion = new DateTime(2026, 1, 1) }
        );

        mb.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = 1,
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                PersonaId = 1,
                PerfilId = 1,
                FechaCreacion = new DateTime(2026, 1, 1)
            }
        );
    }
}
