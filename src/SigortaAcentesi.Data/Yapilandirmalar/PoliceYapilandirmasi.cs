using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

/// <summary>
/// Police hiyerarşisi TPH (Table per Hierarchy) ile tek "Policeler" tablosuna eşlenir.
/// Satırın hangi alt sınıfa ait olduğu "PoliceTipi" sütununda tutulur.
/// </summary>
public class PoliceYapilandirmasi : IEntityTypeConfiguration<Police>
{
    public const string DiscriminatorSutunu = "PoliceTipi";

    public void Configure(EntityTypeBuilder<Police> builder)
    {
        builder.ToTable("Policeler");
        builder.HasKey(p => p.Id);

        builder.HasDiscriminator<string>(DiscriminatorSutunu)
            .HasValue<KaskoPolice>("Kasko")
            .HasValue<TrafikPolice>("Trafik")
            .HasValue<KonutPolice>("Konut")
            .HasValue<SaglikPolice>("Saglik");
        builder.Property<string>(DiscriminatorSutunu).HasMaxLength(20);

        builder.Property(p => p.PoliceNo).HasMaxLength(20).IsRequired();
        builder.HasIndex(p => p.PoliceNo).IsUnique();

        builder.Property(p => p.BaslangicTarihi).HasColumnType("date");
        builder.Property(p => p.BitisTarihi).HasColumnType("date");
        builder.HasIndex(p => p.BitisTarihi);

        builder.Property(p => p.Prim).HasColumnType("decimal(18,2)");
        builder.Property(p => p.Durum).HasConversion<string>().HasMaxLength(20);

        // Poliçesi olan müşteri ve temsilci silinemez.
        builder.HasOne(p => p.Musteri)
            .WithMany(m => m.Policeler)
            .HasForeignKey(p => p.MusteriId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Temsilci)
            .WithMany(t => t.Policeler)
            .HasForeignKey(p => p.TemsilciId)
            .OnDelete(DeleteBehavior.Restrict);

        // Poliçe silinince hasar ve taksitleri de silinir.
        builder.HasMany(p => p.Hasarlar)
            .WithOne(h => h.Police)
            .HasForeignKey(h => h.PoliceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Taksitler)
            .WithOne(t => t.Police)
            .HasForeignKey(t => t.PoliceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
