using Granja.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Granja.Infrastructure.Data;

public class GranjaDbContext(DbContextOptions<GranjaDbContext> options) : DbContext(options)
{
    public DbSet<GranjaEntidad> Granjas => Set<GranjaEntidad>();
    public DbSet<ProduccionLeche> Producciones => Set<ProduccionLeche>();
    public DbSet<LoteProducto> Lotes => Set<LoteProducto>();
    public DbSet<Venta> Ventas => Set<Venta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GranjaDbContext).Assembly);
}
