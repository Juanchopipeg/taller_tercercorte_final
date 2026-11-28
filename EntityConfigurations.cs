using Granja.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Granja.Infrastructure.Data.Configurations;

public class GranjaConfiguration : IEntityTypeConfiguration<GranjaEntidad>
{
    public void Configure(EntityTypeBuilder<GranjaEntidad> builder)
    {
        builder.Ignore(g => g.NumeroVacas);
        builder.Property(g => g.LitrosPorVaca).HasPrecision(18, 3);
        builder.HasMany(g => g.Vacas).WithOne().HasForeignKey("GranjaId").IsRequired();
        builder.HasMany(g => g.Parametros).WithOne().HasForeignKey("GranjaId").IsRequired();
    }
}

public class VacaConfiguration : IEntityTypeConfiguration<Vaca>
{
    public void Configure(EntityTypeBuilder<Vaca> builder)
    {
        builder.Property(v => v.Nombre).HasMaxLength(60).IsRequired();
    }
}

public class ParametroProductoConfiguration : IEntityTypeConfiguration<ParametroProducto>
{
    public void Configure(EntityTypeBuilder<ParametroProducto> builder)
    {
        builder.Property(p => p.Tipo).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.LitrosPorUnidad).HasPrecision(18, 3);
        builder.Property(p => p.Precio).HasPrecision(18, 2);
    }
}

public class ProduccionLecheConfiguration : IEntityTypeConfiguration<ProduccionLeche>
{
    public void Configure(EntityTypeBuilder<ProduccionLeche> builder)
    {
        builder.Ignore(p => p.LitrosProducidos);
        builder.Ignore(p => p.LitrosDisponibles);
        builder.HasIndex(p => p.Fecha).IsUnique();
        builder.Property(p => p.LitrosTransformados).HasPrecision(18, 3);
        builder.HasMany(p => p.Ordenos).WithOne().HasForeignKey("ProduccionLecheId").IsRequired();
    }
}

public class OrdenoVacaConfiguration : IEntityTypeConfiguration<OrdenoVaca>
{
    public void Configure(EntityTypeBuilder<OrdenoVaca> builder)
    {
        builder.Property<int>("ProduccionLecheId");
        builder.Property(o => o.Litros).HasPrecision(18, 3);
        builder.HasOne(o => o.Vaca).WithMany().HasForeignKey(o => o.VacaId)
            .OnDelete(DeleteBehavior.Restrict);
        // RN-01: una sola vez por fecha y por vaca.
        builder.HasIndex("ProduccionLecheId", nameof(OrdenoVaca.VacaId)).IsUnique();
    }
}

public class LoteProductoConfiguration : IEntityTypeConfiguration<LoteProducto>
{
    public void Configure(EntityTypeBuilder<LoteProducto> builder)
    {
        builder.Ignore(l => l.CantidadVendida);
        builder.Property(l => l.Tipo).HasConversion<string>().HasMaxLength(20);
        builder.Property(l => l.LitrosUsados).HasPrecision(18, 3);
        builder.Property(l => l.CantidadInicial).HasPrecision(18, 3);
        builder.Property(l => l.CantidadDisponible).HasPrecision(18, 3);
        builder.Property(l => l.CantidadDanada).HasPrecision(18, 3);
        builder.HasIndex(l => new { l.Tipo, l.FechaProduccion });
    }
}

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.Property(v => v.Tipo).HasConversion<string>().HasMaxLength(20);
        builder.Property(v => v.Cantidad).HasPrecision(18, 3);
        builder.Property(v => v.PrecioUnitario).HasPrecision(18, 2);
        builder.Property(v => v.Total).HasPrecision(18, 2);
        builder.HasMany(v => v.Detalles).WithOne().HasForeignKey("VentaId").IsRequired();
    }
}

public class VentaDetalleConfiguration : IEntityTypeConfiguration<VentaDetalle>
{
    public void Configure(EntityTypeBuilder<VentaDetalle> builder)
    {
        builder.Property(d => d.Cantidad).HasPrecision(18, 3);
        builder.HasOne<LoteProducto>().WithMany().HasForeignKey(d => d.LoteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
