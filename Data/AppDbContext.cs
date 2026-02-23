using Microsoft.EntityFrameworkCore;

namespace MiServicioAPI.Data
{
    // El Modelo (La Tabla)
    public class Registro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }

    // El Contexto (La Conexión)
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Registro> Registros { get; set; }
    }
}