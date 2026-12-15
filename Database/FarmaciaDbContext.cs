using FarmaciaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaApp.Database;

public class FarmaciaDbContext : DbContext
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();

    public FarmaciaDbContext(DbContextOptions<FarmaciaDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Cedula).IsRequired().HasMaxLength(20);
            entity.Property(c => c.Telefono).HasMaxLength(20);
            entity.Property(c => c.Email).HasMaxLength(100);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Categoria).HasMaxLength(50);
            entity.Property(p => p.Precio).HasColumnType("decimal(10,2)");
        });
    }
}
