using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Configurations;

public class MainReceptionResourceConfiguration : IEntityTypeConfiguration<MainReceptionResource>
{
    public void Configure(EntityTypeBuilder<MainReceptionResource> builder)
    {
        builder.HasKey(m => m.Number); 

        builder.Property(m => m.Date)
               .IsRequired();

        builder.HasMany(m => m.Resources)
               .WithOne(r => r.MainReceptionResource)
               .HasForeignKey(r => r.MainReceptionResourceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}