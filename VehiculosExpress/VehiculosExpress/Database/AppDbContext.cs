
using Microsoft.EntityFrameworkCore;
using VehiculosExpress.Models;

namespace VehiculosExpress.Database
{
   
    internal class AppDbContext : DbContext
    {
        private readonly string _dbPath;

        public DbSet<Vehiculos> Vehiculos { get; set; } = null!;

        public AppDbContext(string dbPath)
        {
            _dbPath = dbPath;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={_dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Vehiculos>(entity =>
            {
                entity.ToTable("Vehiculos");
                entity.HasKey(v => v.Id);

                entity.Property(v => v.Marca)
                      .IsRequired();

                entity.Property(v => v.Modelo)
                      .IsRequired();

                entity.Property(v => v.Color)
                      .IsRequired();

                entity.Property(v => v.Anio)
                      .IsRequired();
            });
        }
    }
}