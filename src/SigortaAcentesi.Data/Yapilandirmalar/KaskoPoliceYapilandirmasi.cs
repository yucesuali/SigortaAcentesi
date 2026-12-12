using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

public class KaskoPoliceYapilandirmasi : IEntityTypeConfiguration<KaskoPolice>
{
    public void Configure(EntityTypeBuilder<KaskoPolice> builder)
    {
        // Plaka sütunu trafik poliçesiyle ortak kullanılır.
        builder.Property(k => k.Plaka).HasColumnName("Plaka").HasMaxLength(12);
        builder.Property(k => k.MarkaModel).HasMaxLength(60);
        builder.Property(k => k.AracDegeri).HasColumnType("decimal(18,2)");
    }
}
