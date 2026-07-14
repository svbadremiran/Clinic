using Clinic.Domain.InvoiceDetailAggregate;
using Clinic.Domain.InvoiceAggregate;
using Clinic.Domain.StaffAggregate;
using Clinic.Domain.PositionAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.Infrastructure.Configurations;

internal sealed class InvoiceDetailConfiguration : IEntityTypeConfiguration<InvoiceDetail>
{
    public void Configure(EntityTypeBuilder<InvoiceDetail> builder)
    {
        builder.ToTable("InvoiceDetails");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(id => id.Value, value => new InvoiceDetailId(value));
        builder.Property(x => x.InvoiceId).HasConversion(id => id.Value, value => new InvoiceId(value));
        builder.Property(x => x.StaffId).HasConversion(id => id.Value, value => new StaffId(value));
        builder.Property(x => x.PositionId).HasConversion(id => id.Value, value => new PositionId(value));
    }
}