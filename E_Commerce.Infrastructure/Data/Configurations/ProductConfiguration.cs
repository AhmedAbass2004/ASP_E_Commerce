using E_Commerce.Domain.Enities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(b => b.Name).HasMaxLength(100);
            builder.Property(b => b.Description).HasMaxLength(500);
            builder.Property(b => b.PictureUrl).HasMaxLength(200);
            builder.Property(b => b.Price).HasColumnType("decimal(18, 2)");

            builder.HasOne(b => b.ProductBrand).WithMany().HasForeignKey(p => p.BrandId);
            builder.HasOne(b => b.ProductType).WithMany().HasForeignKey(p => p.TypeId);
        }
    }
}
