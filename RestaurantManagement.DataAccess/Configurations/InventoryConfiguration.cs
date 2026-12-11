
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.DataAccess.Configurations
{
    public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.Quantity)
                   .HasPrecision(18, 2);

            builder.Property(x => x.Unit)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.Property(x => x.MinimumQuantity)
                   .HasPrecision(18, 2);

            builder.Property(x => x.LastUpdated)
                   .IsRequired();

            builder.ToTable("Inventories", table =>
            {
                table.HasCheckConstraint(
                    "CK_Inventories_Quantity",
                    "[Quantity] >= 0");

                table.HasCheckConstraint(
                    "CK_Inventories_MinimumQuantity",
                    "[MinimumQuantity] >= 0");
            });

            builder.HasIndex(x => x.Name)
                   .IsUnique();
        }
    }
}
