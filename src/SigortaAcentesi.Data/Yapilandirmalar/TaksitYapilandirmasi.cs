using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

public class TaksitYapilandirmasi : IEntityTypeConfiguration<Taksit>
{
    public void Configure(EntityTypeBuilder<Taksit> builder)
    {
        builder.ToTable("Taksitler");
        builder.HasKey(t => t.Id);

        // Bir poliçede aynı taksit numarası iki kez olamaz.
        builder.HasIndex(t => new { t.PoliceId, t.TaksitNo }).IsUnique();

        builder.Property(t => t.VadeTarihi).HasColumnType("date");
        builder.Property(t => t.Tutar).HasColumnType("decimal(18,2)");
        builder.Property(t => t.OdemeTarihi).HasColumnType("date");
    }
}
