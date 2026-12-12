using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

public class MusteriYapilandirmasi : KisiYapilandirmasi<Musteri>
{
    protected override void TureOzgu(EntityTypeBuilder<Musteri> builder)
    {
        builder.ToTable("Musteriler");

        builder.Property(m => m.TcKimlikNo).HasMaxLength(11).IsFixedLength().IsUnicode(false).IsRequired();
        builder.HasIndex(m => m.TcKimlikNo).IsUnique();

        builder.Property(m => m.DogumTarihi).HasColumnType("date");
        builder.Property(m => m.Il).HasMaxLength(30).IsRequired();
        builder.Property(m => m.Adres).HasMaxLength(250);
    }
}
