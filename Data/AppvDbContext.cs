using APPVVideoclub.Models;
using Microsoft.EntityFrameworkCore;

namespace APPVVideoclub.Data
{
    public class AppvDbContext : DbContext
    {
        public AppvDbContext(DbContextOptions<AppvDbContext> options) : base(options) { }

        public DbSet<Videoclub> Videoclubs { get; set; }
        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<Socio> Socios { get; set; }
        public DbSet<Administrador> Administradores { get; set; }
        public DbSet<Alquiler> Alquileres { get; set; }
        public DbSet<AlquilerPelicula> AlquilerPeliculas { get; set; }
        public DbSet<Estadistica> Estadisticas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // UNIQUE constraint: a socio can have only 1 estadística per month
            modelBuilder.Entity<Estadistica>()
                .HasIndex(e => new { e.SocioId, e.Anio, e.Mes })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
