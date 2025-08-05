using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Configurations
{
    public class ResursConfiguration : IEntityTypeConfiguration<Resurs>
    {
        public void Configure(EntityTypeBuilder<Resurs> builder)
        {
            builder.ToTable("Resurses");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.IsArchive)
                .IsRequired();

            builder.HasIndex(r => r.Name)
                   .IsUnique();
        }
    }
}
