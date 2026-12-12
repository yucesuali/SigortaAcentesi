using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

public class TrafikPoliceYapilandirmasi : IEntityTypeConfiguration<TrafikPolice>
{
    public void Configure(EntityTypeBuilder<TrafikPolice> builder)
    {
        // Plaka sütunu kasko poliçesiyle ortak kullanılır.
        builder.Property(t => t.Plaka).HasColumnName("Plaka").HasMaxLength(12);
        builder.Property(t => t.AracTipi).HasConversion<string>().HasMaxLength(20);
    }
}
