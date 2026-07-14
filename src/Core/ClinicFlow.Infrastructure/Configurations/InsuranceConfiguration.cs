using Clinic.Domain.InsuranceAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.Infrastructure.Configurations;

internal sealed class InsuranceConfiguration : IEntityTypeConfiguration<Insurance>
{
    public void Configure(EntityTypeBuilder<Insurance> builder)
    {
        builder.ToTable("Insurances");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => new InsuranceId(value));

        builder.Property(x => x.Name).IsRequired().HasMaxLength(500);
        builder.Property(x => x.TokenId).IsRequired().HasMaxLength(50);
    }
}
