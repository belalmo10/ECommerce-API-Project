using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasMany(o => o.Items)
                    .WithOne()
                    .OnDelete(DeleteBehavior.Cascade);

            builder.Property(p => p.SubTotal).HasColumnType("decimal(8,2)");
            builder.OwnsOne(p => p.ShipToAddress , address =>
            {
                address.Property(p => p.FirstName).HasMaxLength(50);
                address.Property(p => p.LastName).HasMaxLength(50);
                address.Property(p => p.City).HasMaxLength(50);
                address.Property(p => p.Country).HasMaxLength(50);
                address.Property(p => p.Street).HasMaxLength(50);
            });

            builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(50);
        }
    }
}
