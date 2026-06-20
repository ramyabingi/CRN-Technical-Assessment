using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductName)
               .HasMaxLength(255)
               .IsRequired();

        builder.Property(x => x.CreatedBy)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.CreatedOn)
               .IsRequired();

        builder.Property(x => x.ModifiedBy)
               .HasMaxLength(100);
    }
}