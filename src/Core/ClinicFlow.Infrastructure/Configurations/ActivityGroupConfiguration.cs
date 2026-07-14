using Clinic.Domain.ActivityGroupAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.Infrastructure.Configurations;

internal sealed class ActivityGroupConfiguration : IEntityTypeConfiguration<ActivityGroup>
{
    public void Configure(EntityTypeBuilder<ActivityGroup> builder)
    {
        builder.ToTable("ActivityGroups");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(id => id.Value, value => new ActivityGroupId(value));
        builder.Property(x => x.Name).IsRequired().HasMaxLength(300);
    }
}