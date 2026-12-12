using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

public class KonutPoliceYapilandirmasi : IEntityTypeConfiguration<KonutPolice>
{
    public void Configure(EntityTypeBuilder<KonutPolice> builder)
    {
        builder.Property(k => k.Adres).HasColumnName("KonutAdresi").HasMaxLength(250);
        builder.Property(k => k.BinaDegeri).HasColumnType("decimal(18,2)");
    }
}
