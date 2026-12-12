using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

public class HasarKaydiYapilandirmasi : IEntityTypeConfiguration<HasarKaydi>
{
    public void Configure(EntityTypeBuilder<HasarKaydi> builder)
    {
        builder.ToTable("Hasarlar");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.HasarTarihi).HasColumnType("date");
        builder.Property(h => h.Aciklama).HasMaxLength(500).IsRequired();
        builder.Property(h => h.TalepEdilenTutar).HasColumnType("decimal(18,2)");
        builder.Property(h => h.OdenenTutar).HasColumnType("decimal(18,2)");
        builder.Property(h => h.Durum).HasConversion<string>().HasMaxLength(20);
    }
}
