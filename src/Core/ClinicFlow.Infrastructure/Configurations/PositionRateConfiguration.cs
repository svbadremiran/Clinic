using Clinic.Domain.PositionRateAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.Infrastructure.Configurations;

internal sealed class PositionRateConfiguration : IEntityTypeConfiguration<PositionRate>
{
    public void Configure(EntityTypeBuilder<PositionRate> builder)
    {
        builder.ToTable("PositionRates");
        builder.HasKey(x => new { x.WorkId, x.SematId, x.ShiftId });

        builder.Property(x => x.WorkId).HasConversion(id => id.Value, value => new ActivityId(value));
        builder.Property(x => x.SematId).HasConversion(id => id.Value, value => new PositionId(value));
        builder.Property(x => x.ShiftId).HasConversion(id => id.Value, value => new ShiftId(value));
    }
}