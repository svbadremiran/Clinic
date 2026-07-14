using Clinic.Domain.ActivityAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.Infrastructure.Configurations;

internal sealed class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.ToTable("Activities");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => new ActivityId(value));

        builder.Property(x => x.Name).IsRequired().HasMaxLength(500);
        builder.Property(x => x.GroupId).HasConversion(id => id.Value, value => new ActivityGroupAggregate.ActivityGroupId(value));
        builder.Property(x => x.Abbreviation).HasMaxLength(50);
    }
}
