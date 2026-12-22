using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(p => p.Price).HasColumnType("decimal(8,2)");
            builder.OwnsOne(p => p.Product , product =>
            {
                product.Property(p => p.productName).HasMaxLength(100);
                product.Property(p => p.PictureUrl).HasMaxLength(200);
            });
        }
    }
}
