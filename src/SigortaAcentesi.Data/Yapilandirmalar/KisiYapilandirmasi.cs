using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

/// <summary>
/// Musteri ve Temsilci tablolarının ortak (Kisi'den gelen) sütunlarını eşler.
/// Türe özgü sütunları alt sınıf TureOzgu metodunda ekler.
/// </summary>
public abstract class KisiYapilandirmasi<T> : IEntityTypeConfiguration<T> where T : Kisi
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(k => k.Id);
        builder.Property(k => k.Ad).HasMaxLength(50).IsRequired();
        builder.Property(k => k.Soyad).HasMaxLength(50).IsRequired();
        builder.Property(k => k.Telefon).HasMaxLength(11).IsUnicode(false).IsRequired();
        builder.Property(k => k.Eposta).HasMaxLength(100);

        TureOzgu(builder);
    }

    protected abstract void TureOzgu(EntityTypeBuilder<T> builder);
}
