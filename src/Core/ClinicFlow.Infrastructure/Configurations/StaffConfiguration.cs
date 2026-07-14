using Clinic.Domain.StaffAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.Infrastructure.Configurations;

internal sealed class StaffConfiguration : IEntityTypeConfiguration<Staff>
{
    public void Configure(EntityTypeBuilder<Staff> builder)
    {
        builder.ToTable("Staff");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => new StaffId(value));

        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(350);
        builder.Property(x => x.LastName).IsRequired().HasMaxLength(350);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(500);
    }
}
