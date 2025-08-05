using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Configurations;

public class ReceptionResourceConfiguration : IEntityTypeConfiguration<ReceptionResource>
{
    public void Configure(EntityTypeBuilder<ReceptionResource> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Amount)
               .IsRequired();

        builder.HasOne(r => r.Resurs)
               .WithMany()
               .HasForeignKey(r => r.ResursId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Measurement)
               .WithMany()
               .HasForeignKey(r => r.MeasurementId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.MainReceptionResource)
               .WithMany(m => m.Resources)
               .HasForeignKey(r => r.MainReceptionResourceId)
               .IsRequired();
    }
}