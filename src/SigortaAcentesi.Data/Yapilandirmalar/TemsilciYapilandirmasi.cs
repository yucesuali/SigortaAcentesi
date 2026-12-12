using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

public class TemsilciYapilandirmasi : KisiYapilandirmasi<Temsilci>
{
    protected override void TureOzgu(EntityTypeBuilder<Temsilci> builder)
    {
        builder.ToTable("Temsilciler");

        builder.Property(t => t.KomisyonOrani).HasPrecision(5, 2);
        builder.Property(t => t.IseBaslamaTarihi).HasColumnType("date");
    }
}
