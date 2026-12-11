using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Core.Entities;
namespace RestaurantManagement.DataAccess.Configurations
{
    public class RestaurantTableConfiguration
        : IEntityTypeConfiguration<RestaurantTable>
    {
        public void Configure(EntityTypeBuilder<RestaurantTable> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.TableNumber)
                   .IsRequired();

            builder.HasIndex(t => t.TableNumber)
                   .IsUnique();

            builder.Property(t => t.Capacity)
                   .IsRequired();

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_RestaurantTables_Capacity",
                    "[Capacity] > 0"));

            builder.Property(t => t.IsAvailable)
                   .HasDefaultValue(true);

            builder.HasMany(t => t.Reservations)
                   .WithOne(r => r.RestaurantTable)
                   .HasForeignKey(r => r.RestaurantTableId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(t => t.Orders)
                   .WithOne(o => o.RestaurantTable)
                   .HasForeignKey(o => o.RestaurantTableId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
