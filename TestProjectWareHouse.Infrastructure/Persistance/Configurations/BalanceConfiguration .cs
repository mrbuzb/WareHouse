using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Configurations;

public class BalanceConfiguration : IEntityTypeConfiguration<Balance>
{
    public void Configure(EntityTypeBuilder<Balance> builder)
    {
        builder.ToTable("Balances");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Amount)
               .IsRequired();

        builder.HasOne(b => b.Resusrs)
               .WithMany()
               .HasForeignKey(b => b.ResusrId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Measurement)
               .WithMany()
               .HasForeignKey(b => b.MeasurementId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => b.ResusrId);
        builder.HasIndex(b => b.MeasurementId);
    }
}