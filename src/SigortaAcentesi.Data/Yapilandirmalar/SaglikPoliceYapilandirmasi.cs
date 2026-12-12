using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Yapilandirmalar;

public class SaglikPoliceYapilandirmasi : IEntityTypeConfiguration<SaglikPolice>
{
    public void Configure(EntityTypeBuilder<SaglikPolice> builder)
    {
        builder.Property(s => s.KapsamTuru).HasConversion<string>().HasMaxLength(20);
    }
}
